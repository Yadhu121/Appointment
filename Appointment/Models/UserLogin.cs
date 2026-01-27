using System.Data;
using System.Data.SqlClient;

namespace Appointment.Models
{
    public class UserLogin
    {
        private readonly DBConnect _db;

        public UserLogin(DBConnect db)
        {
            _db = db; 
        }

        public (int status, int UserId, string? FullName) Login (LoginModel model)
        {
            using (var con = _db.GetConnection())
            using (var cmd = new SqlCommand("sp_Login", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Email", model.Email);

                con.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return (-1, 0, null);

                    int userId = Convert.ToInt32(reader["UserId"]);
                    string fullName = reader["FullName"].ToString()!;
                    string dbHash = reader["PasswordHash"].ToString()!;

                    bool valid = BCrypt.Net.BCrypt.Verify(model.Password, dbHash);

                    if (!valid)
                        return (-2, 0, null);

                    return (1, userId, fullName);
                }
            }
        }
    }
}
