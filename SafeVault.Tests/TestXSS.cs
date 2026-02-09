using NUnit.Framework;
using SafeVault.Models;
using SafeVault.Services;

namespace SafeVault.Tests
{
    [TestFixture]
    public class TestXSS
    {
        [Test]
        public void XSSPayload_ShouldBeRejected()
        {
            var validator = new InputValidator();
            var input = new UserInput
            {
                Username = "<script>alert('xss')</script>",
                Email = "test@example.com"
            };

            Assert.Throws<ArgumentException>(() => validator.Validate(input));
        }
    }
}
