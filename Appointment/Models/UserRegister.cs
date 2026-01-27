using System.Data.SqlClient;
using System.Data;
using System.Runtime.CompilerServices;

namespace Appointment.Models
{
    public class UserRegister
    {
        private readonly DBConnect _db;

        public UserRegister(DBConnect db)
        {
            _db = db; 
        }

        public int RegisterUser(RegistrationModel model)
        {
            string PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);

            using (var con = _db.GetConnection())
            {
                con.Open();
                using (var cmd = new SqlCommand("sp_Register", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FullName", model.FullName);
                    cmd.Parameters.AddWithValue("@Email", model.Email);
                    cmd.Parameters.AddWithValue("@Phone", model.Phone);
                    cmd.Parameters.AddWithValue("@PasswordHash", PasswordHash);

                    int status = Convert.ToInt32(cmd.ExecuteScalar());

                    return status;
                }
            }
        }
    }
}
