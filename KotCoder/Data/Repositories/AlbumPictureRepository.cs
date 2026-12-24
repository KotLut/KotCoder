using KotCoder.Models;
using Microsoft.Data.Sqlite;

namespace KotCoder.Data.Repositories
{
    /// <summary>Управляет составом альбомов по ключу из номера альбома и номера рисунка.</summary>
    public sealed class AlbumPictureRepository
    {
        private readonly DatabaseConnectionFactory _factory;

        /// <summary>Подключает фабрику соединений.</summary>
        /// <param name="factory">Фабрика SQLite.</param>
        public AlbumPictureRepository(DatabaseConnectionFactory factory)
        {
            _factory = factory;
        }

        /// <summary>Читает рисунки с подписями для выбранного альбома.</summary>
        /// <param name="albumId">Ключ альбома.</param>
        /// <returns>Список в порядке показа.</returns>
        public List<AlbumPicture> GetItems(long albumId)
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "SELECT p.Id, p.Title, p.EncodedData, p.Color, ap.Caption, ap.Position " +
                "FROM AlbumPictures AS ap JOIN Pictures AS p ON p.Id = ap.PictureId " +
                "WHERE ap.AlbumId = $album ORDER BY ap.Position;";
            command.Parameters.AddWithValue("$album", albumId);
            using SqliteDataReader reader = command.ExecuteReader();
            List<AlbumPicture> items = new List<AlbumPicture>();
            while (reader.Read())
            {
                items.Add(new AlbumPicture(albumId, PictureRepository.ReadPicture(reader),
                    reader.IsDBNull(4) ? null : reader.GetString(4), reader.GetInt32(5)));
            }

            return items;
        }

        /// <summary>Записывает связь и перестраивает порядок в одной транзакции.</summary>
        /// <param name="albumId">Ключ альбома.</param>
        /// <param name="pictureId">Ключ рисунка.</param>
        /// <param name="caption">Подпись внутри альбома.</param>
        /// <param name="position">Новое место в альбоме.</param>
        /// <param name="editing">Истина для изменения существующей связи.</param>
        /// <returns>Ложь при устаревших данных или неверной позиции.</returns>
        public bool Save(long albumId, long pictureId, string? caption, int position, bool editing)
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteTransaction transaction = connection.BeginTransaction();
            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.Parameters.AddWithValue("$album", albumId);
            List<long> order = ReadOrder(command);
            if (order.Remove(pictureId) != editing || position < 1 || position > order.Count + 1)
            {
                return false;
            }

            command.Parameters.AddWithValue("$picture", pictureId);
            command.Parameters.AddWithValue("$caption", (object?)caption ?? DBNull.Value);
            if (editing)
            {
                command.CommandText = "UPDATE AlbumPictures SET Caption = $caption " +
                    "WHERE AlbumId = $album AND PictureId = $picture;";
            }
            else
            {
                command.CommandText = "INSERT INTO AlbumPictures (AlbumId, PictureId, Caption, Position) " +
                    "SELECT $album, $picture, $caption, " +
                    "(SELECT COALESCE(MAX(Position), 0) + 1 FROM AlbumPictures WHERE AlbumId = $album) " +
                    "WHERE EXISTS (SELECT 1 FROM Albums WHERE Id = $album) " +
                    "AND EXISTS (SELECT 1 FROM Pictures WHERE Id = $picture);";
            }

            if (command.ExecuteNonQuery() != 1)
            {
                return false;
            }

            order.Insert(position - 1, pictureId);
            WriteOrder(command, order);
            transaction.Commit();
            return true;
        }

        /// <summary>Убирает связь и закрывает пропуск в нумерации.</summary>
        /// <param name="albumId">Ключ альбома.</param>
        /// <param name="pictureId">Ключ рисунка.</param>
        /// <returns>Истина, если связь существовала.</returns>
        public bool Remove(long albumId, long pictureId)
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteTransaction transaction = connection.BeginTransaction();
            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = "DELETE FROM AlbumPictures WHERE AlbumId = $album AND PictureId = $picture;";
            command.Parameters.AddWithValue("$album", albumId);
            command.Parameters.AddWithValue("$picture", pictureId);
            if (command.ExecuteNonQuery() != 1)
            {
                return false;
            }

            WriteOrder(command, ReadOrder(command));
            transaction.Commit();
            return true;
        }

        /// <summary>Читает текущий порядок внутри транзакции.</summary>
        /// <param name="command">Команда с параметром альбома.</param>
        /// <returns>Ключи рисунков по возрастанию позиции.</returns>
        private static List<long> ReadOrder(SqliteCommand command)
        {
            command.CommandText = "SELECT PictureId FROM AlbumPictures WHERE AlbumId = $album ORDER BY Position;";
            using SqliteDataReader reader = command.ExecuteReader();
            List<long> order = new List<long>();
            while (reader.Read())
            {
                order.Add(reader.GetInt64(0));
            }

            return order;
        }

        /// <summary>Временно сдвигает позиции за максимальную, затем нумерует их с единицы без конфликтов UNIQUE.</summary>
        /// <param name="command">Команда в транзакции с ключами альбома и рисунка.</param>
        /// <param name="order">Новый порядок ключей рисунков.</param>
        private static void WriteOrder(SqliteCommand command, List<long> order)
        {
            command.CommandText = "SELECT COALESCE(MAX(Position), 0) FROM AlbumPictures WHERE AlbumId = $album;";
            long offset = Convert.ToInt64(command.ExecuteScalar());
            command.CommandText = "UPDATE AlbumPictures SET Position = Position + $offset WHERE AlbumId = $album;";
            command.Parameters.AddWithValue("$offset", offset);
            command.ExecuteNonQuery();

            command.CommandText = "UPDATE AlbumPictures SET Position = $position " +
                "WHERE AlbumId = $album AND PictureId = $picture;";
            command.Parameters.Add("$position", SqliteType.Integer);
            int position = 0;
            foreach (long pictureId in order)
            {
                position++;
                command.Parameters["$picture"].Value = pictureId;
                command.Parameters["$position"].Value = position;
                command.ExecuteNonQuery();
            }
        }
    }
}
