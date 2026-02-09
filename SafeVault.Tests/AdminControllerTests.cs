using NUnit.Framework;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SafeVault.Controllers;

namespace SafeVault.Tests
{
    public class AdminControllerTests
    {
        [Test]
        public void Dashboard_NonAdmin_ShouldRedirectToAccessDenied()
        {
            var controller = new AdminController();
            controller.ControllerContext.HttpContext = new DefaultHttpContext();
            controller.HttpContext.Session = new FakeSession();
            controller.HttpContext.Session.SetString("Role", "user");

            var result = controller.Dashboard() as RedirectToActionResult;

            Assert.AreEqual("AccessDenied", result.ActionName);
            Assert.AreEqual("Auth", result.ControllerName);
        }

        [Test]
        public void Dashboard_Admin_ShouldReturnView()
        {
            var controller = new AdminController();
            controller.ControllerContext.HttpContext = new DefaultHttpContext();
            controller.HttpContext.Session = new FakeSession();
            controller.HttpContext.Session.SetString("Role", "admin");

            var result = controller.Dashboard();

            Assert.IsInstanceOf<ViewResult>(result);
        }
    }
}
