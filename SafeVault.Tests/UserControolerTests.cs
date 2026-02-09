using NUnit.Framework;
using Moq;
using Microsoft.AspNetCore.Mvc;
using SafeVault.Controllers;
using SafeVault.Models;
using SafeVault.Services;

namespace SafeVault.Tests
{
    public class UserControllerTests
    {
        private InputValidator _validator;
        private Mock<UserRepository> _repo;

        [SetUp]
        public void Setup()
        {
            _validator = new InputValidator();
            _repo = new Mock<UserRepository>("FakeConnection");
        }

        [Test]
        public void Submit_InvalidUsername_ShouldReturnBadRequest()
        {
            var controller = new UserController(_validator, _repo.Object);

            var input = new UserInput
            {
                Username = "<script>",
                Email = "test@example.com"
            };

            var result = controller.Submit(input);

            Assert.IsInstanceOf<BadRequestObjectResult>(result);
        }

        [Test]
        public void Submit_ValidInput_ShouldReturnSuccess()
        {
            var validator = new InputValidator();
            var repo = new FakeUserRepository();

            var controller = new UserController(validator, repo);

            var input = new UserInput
            {
                Username = "validUser",
                Email = "test@example.com"
            };

            var result = controller.Submit(input);

            Assert.IsInstanceOf<ContentResult>(result);
            Assert.IsTrue(repo.AddUserCalled);
        }


    }
}
