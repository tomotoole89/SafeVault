using System.Text.RegularExpressions;
using SafeVault.Models;

namespace SafeVault.Services
{
    public class InputValidator
    {
        // Original validation method (kept for compatibility)
        public void Validate(UserInput input)
        {
            if (!IsValidUsername(input.Username))
                throw new ArgumentException("Invalid username");

            if (!IsValidEmail(input.Email))
                throw new ArgumentException("Invalid email");
        }

        // New reusable username validator
        public bool IsValidUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            // 3–100 chars, alphanumeric + underscore
            return Regex.IsMatch(username, "^[A-Za-z0-9_]{3,100}$");
        }

        // New reusable email validator
        public bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            if (email.Length > 100)
                return false;

            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        // New XSS protection method
        public bool IsSafeText(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            // Reject HTML/script characters
            return !Regex.IsMatch(input, @"[<>/]");
        }
    }
}
