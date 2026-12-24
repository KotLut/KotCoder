using KotCoder.Models;
using Microsoft.Data.Sqlite;

namespace KotCoder.Data.Repositories
{
    /// <summary>Работает с общей библиотекой рисунков.</summary>
    public sealed class PictureRepository
    {
        private readonly DatabaseConnectionFactory _factory;

        /// <summary>Подключает фабрику соединений.</summary>
        /// <param name="factory">Фабрика SQLite.</param>
        public PictureRepository(DatabaseConnectionFactory factory)
        {
            _factory = factory;
        }

        /// <summary>Получает рисунки библиотеки.</summary>
        /// <param name="authorId">Для профиля — только рисунки из альбомов этого автора.</param>
        /// <returns>Рисунки от новых к старым.</returns>
        public List<Picture> GetAll(long? authorId = null)
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Title, EncodedData, Color FROM Pictures ";
            if (authorId.HasValue)
            {
                command.CommandText += "WHERE Id IN (SELECT ap.PictureId FROM AlbumPictures AS ap " +
                    "JOIN Albums AS a ON a.Id = ap.AlbumId WHERE a.AuthorId = $authorId) ";
                command.Parameters.AddWithValue("$authorId", authorId.Value);
            }

            command.CommandText += "ORDER BY Id DESC;";
            using SqliteDataReader reader = command.ExecuteReader();
            List<Picture> pictures = new List<Picture>();
            while (reader.Read())
            {
                pictures.Add(ReadPicture(reader));
            }

            return pictures;
        }

        /// <summary>Получает один рисунок.</summary>
        /// <param name="id">Ключ рисунка.</param>
        /// <returns>Рисунок или null.</returns>
        public Picture? Find(long id)
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Title, EncodedData, Color FROM Pictures WHERE Id = $id;";
            command.Parameters.AddWithValue("$id", id);
            using SqliteDataReader reader = command.ExecuteReader();
            return reader.Read() ? ReadPicture(reader) : null;
        }

        /// <summary>Читает первые четыре поля запроса библиотеки или альбома.</summary>
        /// <param name="reader">Текущая строка с ключом, названием, RLE и цветом.</param>
        /// <returns>Рисунок из библиотеки.</returns>
        internal static Picture ReadPicture(SqliteDataReader reader)
        {
            return new Picture(reader.GetInt64(0), reader.GetString(1), reader.GetString(2), reader.GetString(3));
        }

        /// <summary>Создаёт рисунок или обновляет его во всех альбомах.</summary>
        /// <param name="id">Ключ или null для добавления.</param>
        /// <param name="title">Название рисунка.</param>
        /// <param name="data">Закодированный текст.</param>
        /// <param name="color">Цвет рисунка.</param>
        /// <returns>Истина при записи одной строки.</returns>
        public bool Save(long? id, string title, string data, string color)
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteCommand command = connection.CreateCommand();
            if (id.HasValue)
            {
                command.CommandText = "UPDATE Pictures SET Title = $title, EncodedData = $data, Color = $color WHERE Id = $id;";
                command.Parameters.AddWithValue("$id", id.Value);
            }
            else
            {
                command.CommandText = "INSERT INTO Pictures (Title, EncodedData, Color) VALUES ($title, $data, $color);";
            }

            command.Parameters.AddWithValue("$title", title);
            command.Parameters.AddWithValue("$data", data);
            command.Parameters.AddWithValue("$color", color);
            return command.ExecuteNonQuery() == 1;
        }

        /// <summary>Удаляет только рисунок без связей с альбомами.</summary>
        /// <param name="id">Ключ рисунка.</param>
        /// <returns>Истина при успешном удалении.</returns>
        public bool Delete(long id)
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Pictures WHERE Id = $id " +
                "AND NOT EXISTS (SELECT 1 FROM AlbumPictures WHERE PictureId = $id);";
            command.Parameters.AddWithValue("$id", id);
            return command.ExecuteNonQuery() == 1;
        }
    }
}
