using Npgsql;

namespace NotificationApp.Database
{
    public static class DbConnectionFactory
    {
        private static readonly string _connectionString =
            "Host=localhost;Port=5432;Username=postgres;Password=Shethu@2128;Database=notificationdb";

        public static NpgsqlConnection CreateConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }
    }
}