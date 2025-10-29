using System.Data.SqlClient;

namespace _24521790_NT106_TH2
{
    public static class DatabaseHelper
    {
        private static string connectionString =
            "Server=localhost;Database=MonAnDB;Trusted_Connection=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
