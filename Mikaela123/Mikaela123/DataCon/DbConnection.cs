using MySql.Data.MySqlClient;

namespace Mikaela123.DataCon
{
    public class DbConnection
    {
        private static string connectionString =
            "server=localhost;user id=root;password=2025;database=mikaela_restaurant;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
