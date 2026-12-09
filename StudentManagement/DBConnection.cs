
using MySql.Data.MySqlClient;

namespace StudentManagement
{
    public class DBConnection
    {
        private static string connectionString =
            "Server=localhost;" +
            "Port=3306;" +
            "Database=student_management;" +
            "Uid=root;" +
            "Pwd=Orgil0221@;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
