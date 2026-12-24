using KotCoder.Models;
using Microsoft.Data.Sqlite;

namespace KotCoder.Data.Repositories
{
    /// <summary>Читает альбомы вместе с именами авторов и изменяет таблицу Albums.</summary>
    public sealed class AlbumRepository
    {
        private const string SelectAlbums =
            "SELECT p.Id, p.Title, p.EncodedData, p.Color, " +
            "a.Id, a.AuthorId, s.Name, a.Title, a.Description, a.CreatedAt, " +
            "(SELECT COUNT(*) FROM AlbumPictures WHERE AlbumId = a.Id) " +
            "FROM Albums AS a INNER JOIN Authors AS s ON s.Id = a.AuthorId " +
            "LEFT JOIN Pictures AS p ON p.Id = (SELECT PictureId FROM AlbumPictures " +
            "WHERE AlbumId = a.Id ORDER BY Position LIMIT 1) ";

        private readonly DatabaseConnectionFactory _factory;

        /// <summary>Подключает фабрику соединений.</summary>
        /// <param name="factory">Фабрика соединений SQLite.</param>
        public AlbumRepository(DatabaseConnectionFactory factory)
        {
            _factory = factory;
        }

        /// <summary>Читает все альбомы, начиная с последних созданных.</summary>
        /// <param name="authorId">Ключ автора или null для всех альбомов.</param>
        /// <returns>Список альбомов с именами авторов.</returns>
        public List<Album> GetAll(long? authorId = null)
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = SelectAlbums;
            if (authorId.HasValue)
            {
                command.CommandText += "WHERE a.AuthorId = $authorId ";
                command.Parameters.AddWithValue("$authorId", authorId.Value);
            }

            command.CommandText += "ORDER BY a.CreatedAt DESC, a.Id DESC;";
            using SqliteDataReader reader = command.ExecuteReader();
            List<Album> albums = new List<Album>();
            while (reader.Read())
            {
                albums.Add(ReadAlbum(reader));
            }

            return albums;
        }

        /// <summary>Ищет альбом по ключу.</summary>
        /// <param name="id">Идентификатор альбома.</param>
        /// <returns>Найденный альбом или null.</returns>
        public Album? Find(long id)
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = SelectAlbums + "WHERE a.Id = $id;";
            command.Parameters.AddWithValue("$id", id);
            using SqliteDataReader reader = command.ExecuteReader();
            return reader.Read() ? ReadAlbum(reader) : null;
        }

        /// <summary>Читает текущую строку объединённых таблиц.</summary>
        /// <param name="reader">Результат запроса альбомов.</param>
        /// <returns>Альбом с данными автора.</returns>
        private static Album ReadAlbum(SqliteDataReader reader)
        {
            Picture? cover = reader.IsDBNull(0) ? null : PictureRepository.ReadPicture(reader);
            string? description = reader.IsDBNull(8) ? null : reader.GetString(8);
            return new Album(reader.GetInt64(4), reader.GetInt64(5), reader.GetString(6),
                reader.GetString(7), description, reader.GetDateTimeOffset(9), reader.GetInt64(10), cover);
        }

        /// <summary>Добавляет альбом, если выбранный автор существует.</summary>
        /// <param name="authorId">Идентификатор автора.</param>
        /// <param name="title">Название альбома.</param>
        /// <param name="description">Описание альбома.</param>
        /// <returns>Истина, если альбом добавлен.</returns>
        public bool Create(long authorId, string title, string? description)
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "INSERT INTO Albums (AuthorId, Title, Description) " +
                "SELECT Id, $title, $description FROM Authors WHERE Id = $authorId;";
            AddParameters(command, authorId, title, description);
            return command.ExecuteNonQuery() == 1;
        }

        /// <summary>Меняет данные альбома с сохранением даты создания.</summary>
        /// <param name="id">Идентификатор альбома.</param>
        /// <param name="authorId">Идентификатор выбранного автора.</param>
        /// <param name="title">Новое название.</param>
        /// <param name="description">Новое описание.</param>
        /// <returns>Истина, если альбом и автор существуют и запись обновлена.</returns>
        public bool Update(long id, long authorId, string title, string? description)
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "UPDATE Albums SET AuthorId = $authorId, Title = $title, Description = $description " +
                "WHERE Id = $id AND EXISTS (SELECT 1 FROM Authors WHERE Id = $authorId);";
            command.Parameters.AddWithValue("$id", id);
            AddParameters(command, authorId, title, description);
            return command.ExecuteNonQuery() == 1;
        }

        /// <summary>Задаёт параметры записи альбома.</summary>
        /// <param name="command">Команда добавления или обновления.</param>
        /// <param name="authorId">Ключ автора.</param>
        /// <param name="title">Название альбома.</param>
        /// <param name="description">Описание альбома.</param>
        private static void AddParameters(SqliteCommand command, long authorId, string title, string? description)
        {
            command.Parameters.AddWithValue("$authorId", authorId);
            command.Parameters.AddWithValue("$title", title);
            command.Parameters.AddWithValue("$description", (object?)description ?? DBNull.Value);
        }

        /// <summary>Удаляет альбом. SQLite удаляет его связи с рисунками.</summary>
        /// <param name="id">Идентификатор альбома.</param>
        /// <returns>Истина, если альбом удалён.</returns>
        public bool Delete(long id)
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Albums WHERE Id = $id;";
            command.Parameters.AddWithValue("$id", id);
            return command.ExecuteNonQuery() == 1;
        }
    }
}
