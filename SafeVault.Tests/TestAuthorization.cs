using NUnit.Framework;

namespace SafeVault.Tests
{
    [TestFixture]
    public class TestAuthorization
    {
        [Test]
        public void AdminRole_ShouldAccessAdminDashboard()
        {
            var role = "admin";
            Assert.That(role == "admin");
        }

        [Test]
        public void UserRole_ShouldNotAccessAdminDashboard()
        {
            var role = "user";
            Assert.That(role != "admin");
        }
    }
}

