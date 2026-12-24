using Microsoft.Data.Sqlite;

namespace KotCoder.Data
{
    /// <summary>
    /// Создаёт недостающие таблицы и индексы при запуске приложения.
    /// </summary>
    public static class DatabaseInitializer
    {
        /// <summary>
        /// Выполняет встроенный SQL-сценарий в одной транзакции.
        /// </summary>
        /// <param name="factory">Фабрика соединений с базой KotCoder.</param>
        /// <exception cref="InvalidOperationException">В сборке отсутствует схема базы.</exception>
        /// <exception cref="SqliteException">SQLite не удалось открыть базу или применить схему.</exception>
        public static void Initialize(DatabaseConnectionFactory factory)
        {
            using Stream schema = typeof(DatabaseInitializer).Assembly
                .GetManifestResourceStream("KotCoder.Data.Schema.sql")
                ?? throw new InvalidOperationException("Не найдена схема базы KotCoder.");
            using StreamReader reader = new StreamReader(schema);
            using SqliteConnection connection = factory.CreateConnection();
            connection.Open();

            using SqliteTransaction transaction = connection.BeginTransaction();
            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = reader.ReadToEnd();
            command.ExecuteNonQuery();
            transaction.Commit();
        }
    }
}
