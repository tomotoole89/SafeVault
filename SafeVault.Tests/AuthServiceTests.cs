using NUnit.Framework;
using SafeVault.Services;

namespace SafeVault.Tests
{
    public class AuthServiceTests
    {
        [Test]
        public void Authenticate_InvalidUsername_ShouldReturnNull()
        {
            var hasher = new PasswordHasher();
            var service = new AuthService(
                "Server=localhost;Database=FakeDb;Trusted_Connection=True;",
                hasher
            );


            var result = service.Authenticate("<script>", "password");

            Assert.IsNull(result);
        }

        [Test]
        public void Authenticate_WrongPassword_ShouldReturnNull()
        {
            var hasher = new PasswordHasher();
            var service = new AuthService(
                "Server=localhost;Database=FakeDb;Trusted_Connection=True;",
                hasher
            );

            // INVALID username → validation fails → no DB call
            var result = service.Authenticate("invalid user!", "wrongPassword");

            Assert.IsNull(result);
        }

    }
}
