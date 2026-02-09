using Microsoft.AspNetCore.Mvc;

namespace SafeVault.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(role) || role != "admin")
                return RedirectToAction("AccessDenied", "Auth");

            return View();
        }

    }
}
