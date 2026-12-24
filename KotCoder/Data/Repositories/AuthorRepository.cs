using KotCoder.Models;
using Microsoft.Data.Sqlite;

namespace KotCoder.Data.Repositories
{
    /// <summary>
    /// Читает и изменяет записи таблицы Authors.
    /// </summary>
    public sealed class AuthorRepository
    {
        internal const string SelectAuthors =
            "SELECT p.Id, p.Title, p.EncodedData, p.Color, a.Id, a.Name, a.Description " +
            "FROM Authors AS a LEFT JOIN Pictures AS p ON a.AvatarPictureId = p.Id ";

        private readonly DatabaseConnectionFactory _factory;

        /// <summary>Создаёт репозиторий авторов.</summary>
        /// <param name="factory">Фабрика соединений SQLite.</param>
        public AuthorRepository(DatabaseConnectionFactory factory)
        {
            _factory = factory;
        }

        /// <summary>Получает список авторов.</summary>
        /// <returns>Авторы в порядке идентификаторов.</returns>
        public List<Author> GetAll()
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = SelectAuthors + "ORDER BY a.Id;";
            using SqliteDataReader reader = command.ExecuteReader();
            List<Author> authors = new List<Author>();
            while (reader.Read())
            {
                authors.Add(ReadAuthor(reader));
            }

            return authors;
        }

        /// <summary>Ищет автора по ключу.</summary>
        /// <param name="id">Идентификатор автора.</param>
        /// <returns>Найденный автор или null.</returns>
        public Author? Find(long id)
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = SelectAuthors + "WHERE a.Id = $id;";
            command.Parameters.AddWithValue("$id", id);
            using SqliteDataReader reader = command.ExecuteReader();
            return reader.Read() ? ReadAuthor(reader) : null;
        }

        /// <summary>Преобразует текущую строку результата в объект автора.</summary>
        /// <param name="reader">Результат запроса автора с аватаром.</param>
        /// <returns>Автор из текущей строки.</returns>
        internal static Author ReadAuthor(SqliteDataReader reader)
        {
            Picture? avatar = reader.IsDBNull(0) ? null : PictureRepository.ReadPicture(reader);
            string? description = reader.IsDBNull(6) ? null : reader.GetString(6);
            return new Author(reader.GetInt64(4), reader.GetString(5), description, avatar);
        }

        /// <summary>Добавляет автора в библиотеку.</summary>
        /// <param name="name">Имя автора.</param>
        /// <param name="description">Описание автора.</param>
        /// <param name="avatarId">Ключ рисунка профиля.</param>
        public void Create(string name, string? description, long? avatarId)
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "INSERT INTO Authors (Name, Description, AvatarPictureId) VALUES ($name, $description, $avatar);";
            command.Parameters.AddWithValue("$avatar", (object?)avatarId ?? DBNull.Value);
            command.Parameters.AddWithValue("$name", name);
            command.Parameters.AddWithValue("$description", (object?)description ?? DBNull.Value);
            command.ExecuteNonQuery();
        }

        /// <summary>Изменяет имя и описание автора.</summary>
        /// <param name="id">Идентификатор автора.</param>
        /// <param name="name">Новое имя.</param>
        /// <param name="description">Новое описание.</param>
        /// <param name="avatarId">Ключ рисунка профиля.</param>
        /// <returns>Истина, если запись найдена и обновлена.</returns>
        public bool Update(long id, string name, string? description, long? avatarId)
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "UPDATE Authors SET Name = $name, Description = $description, AvatarPictureId = $avatar WHERE Id = $id;";
            command.Parameters.AddWithValue("$id", id);
            command.Parameters.AddWithValue("$avatar", (object?)avatarId ?? DBNull.Value);
            command.Parameters.AddWithValue("$name", name);
            command.Parameters.AddWithValue("$description", (object?)description ?? DBNull.Value);
            return command.ExecuteNonQuery() == 1;
        }

        /// <summary>Удаляет автора, если у него нет альбомов.</summary>
        /// <param name="id">Идентификатор автора.</param>
        /// <returns>Истина, если запись удалена.</returns>
        public bool Delete(long id)
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Authors WHERE Id = $id " +
                "AND NOT EXISTS (SELECT 1 FROM Albums WHERE AuthorId = $id);";
            command.Parameters.AddWithValue("$id", id);
            return command.ExecuteNonQuery() == 1;
        }
    }
}
