using System.Data.SqlClient;
using System.Drawing;

namespace CarRentalManagementSystem
{
    public static class DB
    {
        public static string connString =
            "Data Source=_THE_SOWRDFISH_\\SQLEXPRESS;Initial Catalog=car3;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connString);
        }
    }
}
