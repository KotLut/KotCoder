using KotCoder.Models;
using KotCoder.ViewModels;
using Microsoft.Data.Sqlite;

namespace KotCoder.Data.Repositories
{
    /// <summary>Загружает счётчики и ограниченные выборки для главной страницы.</summary>
    public sealed class HomeRepository
    {
        private readonly DatabaseConnectionFactory _factory;

        /// <summary>Подключает фабрику соединений.</summary>
        /// <param name="factory">Фабрика SQLite.</param>
        public HomeRepository(DatabaseConnectionFactory factory)
        {
            _factory = factory;
        }

        /// <summary>Читает данные главной страницы в одной транзакции чтения.</summary>
        /// <returns>Сводка, авторы, обложки и пять последних рисунков.</returns>
        public HomeViewModel GetOverview()
        {
            using SqliteConnection connection = _factory.CreateConnection();
            connection.Open();
            using SqliteTransaction transaction = connection.BeginTransaction(deferred: true);
            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText =
                "SELECT (SELECT COUNT(*) FROM Authors), (SELECT COUNT(*) FROM Albums), " +
                "(SELECT COUNT(*) FROM Pictures); " +
                "SELECT Id, Name FROM Authors ORDER BY Id DESC LIMIT 3; " +
                "SELECT p.Id, p.Title, p.EncodedData, p.Color FROM Albums AS a " +
                "LEFT JOIN Pictures AS p ON p.Id = (SELECT PictureId FROM AlbumPictures " +
                "WHERE AlbumId = a.Id ORDER BY Position LIMIT 1) " +
                "ORDER BY a.CreatedAt DESC, a.Id DESC LIMIT 3; " +
                "SELECT Id, Title, EncodedData, Color FROM Pictures ORDER BY Id DESC LIMIT 5;";

            using SqliteDataReader reader = command.ExecuteReader();
            reader.Read();
            long authorCount = reader.GetInt64(0);
            long albumCount = reader.GetInt64(1);
            long pictureCount = reader.GetInt64(2);

            List<Author> authors = new List<Author>();
            reader.NextResult();
            while (reader.Read())
            {
                authors.Add(new Author(reader.GetInt64(0), reader.GetString(1), null));
            }

            List<Picture?> covers = new List<Picture?>();
            reader.NextResult();
            while (reader.Read())
            {
                covers.Add(reader.IsDBNull(0) ? null : PictureRepository.ReadPicture(reader));
            }

            List<Picture> pictures = new List<Picture>();
            reader.NextResult();
            while (reader.Read())
            {
                pictures.Add(PictureRepository.ReadPicture(reader));
            }

            reader.Close();
            transaction.Commit();
            return new HomeViewModel(authorCount, albumCount, pictureCount, authors, covers, pictures);
        }
    }
}
