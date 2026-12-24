using System.Globalization;
using KotCoder.Models;
using KotCoder.Services;
using Microsoft.Data.Sqlite;

namespace KotCoder.Data.Repositories
{
    /// <summary>Читает и сохраняет целый подарочный альбом.</summary>
    public sealed class GiftRepository
    {
        private readonly DatabaseConnectionFactory _factory;

        /// <summary>Подключает фабрику соединений.</summary>
        /// <param name="factory">Фабрика SQLite.</param>
        public GiftRepository(DatabaseConnectionFactory factory)
        {
            _factory = factory;
        }

        /// <summary>Получает снимок альбома одним запросом, включая пустой альбом.</summary>
        /// <param name="id">Ключ альбома.</param>
        /// <returns>Данные для экспорта или null.</returns>
        /// <exception cref="InvalidDataException">Превышены ограничения размера альбома.</exception>
        public KotAlbum? Read(long id)
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "SELECT a.Title, a.Description, s.Name, s.Description, a.CreatedAt, " +
                "p.Title, p.EncodedData, p.Color, ap.Caption " +
                "FROM Albums AS a JOIN Authors AS s ON s.Id = a.AuthorId " +
                "LEFT JOIN AlbumPictures AS ap ON ap.AlbumId = a.Id " +
                "LEFT JOIN Pictures AS p ON p.Id = ap.PictureId " +
                "WHERE a.Id = $id ORDER BY ap.Position;";
            command.Parameters.AddWithValue("$id", id);
            using SqliteDataReader reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            string title = reader.GetString(0);
            string? description = reader.IsDBNull(1) ? null : reader.GetString(1);
            string author = reader.GetString(2);
            string? authorDescription = reader.IsDBNull(3) ? null : reader.GetString(3);
            DateTimeOffset createdAt = reader.GetDateTimeOffset(4);
            List<KotPicture> pictures = new List<KotPicture>();
            int dataLength = 0;
            string encodedData = "";
            do
            {
                if (reader.IsDBNull(5))
                {
                    break;
                }

                encodedData = reader.GetString(6);
                if (pictures.Count >= KotFileService.MaxPictures || encodedData.Length > KotFileService.MaxBytes - dataLength)
                {
                    throw new InvalidDataException("Слишком большой альбом. В файле допускается до 100 рисунков и 5 МиБ.");
                }

                dataLength += encodedData.Length;
                pictures.Add(new KotPicture(reader.GetString(5), encodedData, reader.GetString(7),
                    reader.IsDBNull(8) ? null : reader.GetString(8)));
            } while (reader.Read());

            return new KotAlbum(KotFileService.Version, title, description, author, authorDescription,
                createdAt, pictures.ToArray());
        }

        /// <summary>Создаёт независимые записи во всех четырёх таблицах в одной транзакции.</summary>
        /// <param name="album">Проверенный альбом из файла.</param>
        /// <returns>Ключ нового альбома.</returns>
        /// <exception cref="SqliteException">Запись прервана, изменения откатываются.</exception>
        public long Insert(KotAlbum album)
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteTransaction transaction = connection.BeginTransaction();
            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = "INSERT INTO Authors (Name, Description) VALUES ($name, $description) RETURNING Id;";
            command.Parameters.AddWithValue("$name", album.Author);
            command.Parameters.AddWithValue("$description", (object?)album.AuthorDescription ?? DBNull.Value);
            long authorId = Convert.ToInt64(command.ExecuteScalar());

            command.Parameters.Clear();
            command.CommandText = "INSERT INTO Albums (AuthorId, Title, Description, CreatedAt) " +
                "VALUES ($author, $title, $description, $created) RETURNING Id;";
            command.Parameters.AddWithValue("$author", authorId);
            command.Parameters.AddWithValue("$title", album.Title);
            command.Parameters.AddWithValue("$description", (object?)album.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("$created", album.CreatedAt.UtcDateTime.ToString(
                "yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture));
            long albumId = Convert.ToInt64(command.ExecuteScalar());

            int position = 0;
            foreach (KotPicture picture in album.Pictures)
            {
                position++;
                InsertPicture(command, albumId, picture, position);
            }

            transaction.Commit();
            return albumId;
        }

        /// <summary>Добавляет новый рисунок и его связь с альбомом.</summary>
        /// <param name="command">Команда в транзакции импорта.</param>
        /// <param name="albumId">Новый ключ альбома.</param>
        /// <param name="picture">Данные рисунка.</param>
        /// <param name="position">Номер в порядке показа.</param>
        private static void InsertPicture(SqliteCommand command, long albumId, KotPicture picture, int position)
        {
            command.Parameters.Clear();
            command.CommandText = "INSERT INTO Pictures (Title, EncodedData, Color) " +
                "VALUES ($title, $data, $color) RETURNING Id;";
            command.Parameters.AddWithValue("$title", picture.Title);
            command.Parameters.AddWithValue("$data", picture.EncodedData);
            command.Parameters.AddWithValue("$color", picture.Color);
            long pictureId = Convert.ToInt64(command.ExecuteScalar());

            command.Parameters.Clear();
            command.CommandText = "INSERT INTO AlbumPictures (AlbumId, PictureId, Caption, Position) " +
                "VALUES ($album, $picture, $caption, $position);";
            command.Parameters.AddWithValue("$album", albumId);
            command.Parameters.AddWithValue("$picture", pictureId);
            command.Parameters.AddWithValue("$caption", (object?)picture.Caption ?? DBNull.Value);
            command.Parameters.AddWithValue("$position", position);
            command.ExecuteNonQuery();
        }
    }
}
