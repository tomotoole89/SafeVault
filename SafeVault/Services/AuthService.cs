using Microsoft.Data.SqlClient;
using SafeVault.Models;

namespace SafeVault.Services
{
    public class AuthService
    {
        private readonly string _connectionString;
        private readonly PasswordHasher _hasher;

        public AuthService(string connectionString, PasswordHasher hasher)
        {
            _connectionString = connectionString;
            _hasher = hasher;
        }

        public User Authenticate(string username, string password)
        {
            var validator = new InputValidator();

            // 1. Validate username BEFORE touching the database
            if (!validator.IsValidUsername(username))
                return null;

            // 2. Validate password BEFORE touching the database
            if (string.IsNullOrWhiteSpace(password))
                return null;

            const string sql = @"SELECT UserID, Username, Email, PasswordHash, Role
                         FROM Users WHERE Username = @Username";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Username", username);

            conn.Open(); // <-- Your test should NEVER reach this line

            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
                return null;

            var storedHash = reader["PasswordHash"].ToString();

            if (!_hasher.VerifyPassword(password, storedHash))
                return null;

            return new User
            {
                UserID = (int)reader["UserID"],
                Username = reader["Username"].ToString(),
                Email = reader["Email"].ToString(),
                PasswordHash = storedHash,
                Role = reader["Role"].ToString()
            };
        }



    }
}
