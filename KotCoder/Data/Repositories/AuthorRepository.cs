using KotCoder.Models;
using Microsoft.Data.Sqlite;

namespace KotCoder.Data.Repositories
{
    /// <summary>
    /// Читает и изменяет записи таблицы Authors.
    /// </summary>
    public sealed class AuthorRepository
    {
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
            command.CommandText = "SELECT Id, Name, Description FROM Authors ORDER BY Id;";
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
            command.CommandText = "SELECT Id, Name, Description FROM Authors WHERE Id = $id;";
            command.Parameters.AddWithValue("$id", id);
            using SqliteDataReader reader = command.ExecuteReader();
            return reader.Read() ? ReadAuthor(reader) : null;
        }

        /// <summary>Преобразует текущую строку результата в объект автора.</summary>
        /// <param name="reader">Результат запроса с полями Id, Name и Description.</param>
        /// <returns>Автор из текущей строки.</returns>
        private static Author ReadAuthor(SqliteDataReader reader)
        {
            string? description = reader.IsDBNull(2) ? null : reader.GetString(2);
            return new Author(reader.GetInt64(0), reader.GetString(1), description);
        }

        /// <summary>Добавляет автора в библиотеку.</summary>
        /// <param name="name">Имя автора.</param>
        /// <param name="description">Описание автора.</param>
        public void Create(string name, string? description)
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "INSERT INTO Authors (Name, Description) VALUES ($name, $description);";
            command.Parameters.AddWithValue("$name", name);
            command.Parameters.AddWithValue("$description", (object?)description ?? DBNull.Value);
            command.ExecuteNonQuery();
        }

        /// <summary>Изменяет имя и описание автора.</summary>
        /// <param name="id">Идентификатор автора.</param>
        /// <param name="name">Новое имя.</param>
        /// <param name="description">Новое описание.</param>
        /// <returns>Истина, если запись найдена и обновлена.</returns>
        public bool Update(long id, string name, string? description)
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "UPDATE Authors SET Name = $name, Description = $description WHERE Id = $id;";
            command.Parameters.AddWithValue("$id", id);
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
