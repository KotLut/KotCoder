using Microsoft.Data.Sqlite;

namespace KotCoder.Data
{
    /// <summary>
    /// Создаёт соединения с локальной базой KotCoder.
    /// </summary>
    public sealed class DatabaseConnectionFactory
    {
        private readonly string _connectionString;

        /// <summary>
        /// Подготавливает каталог базы и включает контроль внешних ключей.
        /// </summary>
        /// <param name="environment">Окружение с корневым каталогом приложения.</param>
        public DatabaseConnectionFactory(IWebHostEnvironment environment)
        {
            string directory = Path.Combine(environment.ContentRootPath, "App_Data");
            Directory.CreateDirectory(directory);

            SqliteConnectionStringBuilder settings = new SqliteConnectionStringBuilder();
            settings.DataSource = Path.Combine(directory, "KotCoder.db");
            settings.ForeignKeys = true;
            _connectionString = settings.ToString();
        }

        /// <summary>
        /// Создаёт отдельное соединение с базой.
        /// </summary>
        /// <returns>Закрытое соединение. Вызывающий код открывает и освобождает его.</returns>
        public SqliteConnection CreateConnection()
        {
            return new SqliteConnection(_connectionString);
        }
    }
}
