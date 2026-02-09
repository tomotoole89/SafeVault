using NUnit.Framework;
using SafeVault.Models;
using SafeVault.Services;

namespace SafeVault.Tests
{
    [TestFixture]
    public class TestSQLInjection
    {
        [Test]
        public void SQLInjectionAttempt_ShouldBeRejected()
        {
            var validator = new InputValidator();
            var input = new UserInput
            {
                Username = "admin'; DROP TABLE Users; --",
                Email = "attacker@example.com"
            };

            Assert.Throws<ArgumentException>(() => validator.Validate(input));
        }
    }
}
