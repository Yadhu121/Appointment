using System.Data.SqlClient;

namespace Appointment.Models
{
    public class DBConnect
    {
        private readonly string _conn;

        public DBConnect(IConfiguration config)
        {
            _conn = config.GetConnectionString("DefaultConnection");
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_conn);
        }
    }
}
