using NUnit.Framework;
using SafeVault.Services;

namespace SafeVault.Tests
{
    public class InputValidatorTests
    {
        private InputValidator _validator;

        [SetUp]
        public void Setup()
        {
            _validator = new InputValidator();
        }

        [TestCase("normal_user")]
        [TestCase("User123")]
        public void ValidUsernames_ShouldPass(string username)
        {
            Assert.IsTrue(_validator.IsValidUsername(username));
        }

        [TestCase("<script>alert(1)</script>")]
        [TestCase("'; DROP TABLE Users; --")]
        [TestCase("bad/user")]
        public void InvalidUsernames_ShouldFail(string username)
        {
            Assert.IsFalse(_validator.IsValidUsername(username));
        }

        [TestCase("test@example.com")]
        [TestCase("user123@mail.co.uk")]
        public void ValidEmails_ShouldPass(string email)
        {
            Assert.IsTrue(_validator.IsValidEmail(email));
        }

        [TestCase("<script>alert(1)</script>")]
        [TestCase("bad@@email")]
        [TestCase("invalid.com")]
        public void InvalidEmails_ShouldFail(string email)
        {
            Assert.IsFalse(_validator.IsValidEmail(email));
        }

        [TestCase("hello")]
        [TestCase("safe_text")]
        public void SafeText_ShouldPass(string input)
        {
            Assert.IsTrue(_validator.IsSafeText(input));
        }

        [TestCase("<script>")]
        [TestCase("</html>")]
        [TestCase("/etc/passwd")]
        public void UnsafeText_ShouldFail(string input)
        {
            Assert.IsFalse(_validator.IsSafeText(input));
        }
    }
}
