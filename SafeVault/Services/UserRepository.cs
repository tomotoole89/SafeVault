using Microsoft.Data.SqlClient;
using SafeVault.Models;

namespace SafeVault.Services
{
    public class UserRepository
    {
        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public string ConnectionString => _connectionString;

        public virtual void AddUser(UserInput input)
        {
            var validator = new InputValidator();

            if (!validator.IsValidUsername(input.Username))
                throw new Exception("Invalid username");

            if (!validator.IsValidEmail(input.Email))
                throw new Exception("Invalid email");

            const string sql = @"INSERT INTO Users (Username, Email)
                         VALUES (@Username, @Email);";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Username", input.Username);
            cmd.Parameters.AddWithValue("@Email", input.Email);

            conn.Open();
            cmd.ExecuteNonQuery();
        }


        public void RegisterUser(RegisterInput input, string passwordHash)
        {
            var validator = new InputValidator();

            if (!validator.IsValidUsername(input.Username))
                throw new Exception("Invalid username");

            if (!validator.IsValidEmail(input.Email))
                throw new Exception("Invalid email");

            const string sql = @"INSERT INTO Users (Username, Email, PasswordHash, Role)
                         VALUES (@Username, @Email, @PasswordHash, 'user');";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Username", input.Username);
            cmd.Parameters.AddWithValue("@Email", input.Email);
            cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);

            conn.Open();
            cmd.ExecuteNonQuery();
        }


    }
}
