using NUnit.Framework;
using SafeVault.Models;
using SafeVault.Services;

namespace SafeVault.Tests
{
    [TestFixture]
    public class TestInputValidation
    {
        [Test]
        public void ValidInput_ShouldPass()
        {
            var validator = new InputValidator();
            var input = new UserInput
            {
                Username = "Thomas123",
                Email = "test@example.com"
            };

            Assert.DoesNotThrow(() => validator.Validate(input));
        }

        [Test]
        public void EmptyUsername_ShouldFail()
        {
            var validator = new InputValidator();
            var input = new UserInput
            {
                Username = "",
                Email = "test@example.com"
            };

            Assert.Throws<ArgumentException>(() => validator.Validate(input));
        }
    }
}
