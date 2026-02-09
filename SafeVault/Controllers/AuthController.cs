using Microsoft.AspNetCore.Mvc;
using SafeVault.Models;
using SafeVault.Services;

namespace SafeVault.Controllers
{
    public class AuthController : Controller
    {
        private readonly AuthService _auth;
        private readonly UserRepository _repo;

        public AuthController(AuthService auth, UserRepository repo )
        {
            _auth = auth;
            _repo = repo;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var validator = new InputValidator();

            // Validate username before authentication
            if (!validator.IsValidUsername(username))
                return View("LoginFailed");

            var user = _auth.Authenticate(username, password);

            if (user == null)
                return View("LoginFailed");

            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Role", user.Role);

            return RedirectToAction("Index", "User");
        }


        public IActionResult AccessDenied()
        {
            return View();
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }


        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterInput input)
        {
            try
            {
                var validator = new InputValidator();

                if (!validator.IsValidUsername(input.Username))
                    return BadRequest("Invalid username");

                if (!validator.IsValidEmail(input.Email))
                    return BadRequest("Invalid email");

                if (!validator.IsSafeText(input.Password))
                    return BadRequest("Invalid password");

                var hasher = new PasswordHasher();
                var hash = hasher.HashPassword(input.Password);

                _repo.RegisterUser(input, hash);

                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }




        /*public IActionResult Hash(string password)
        {
            var hasher = new PasswordHasher();
            var hash = hasher.HashPassword(password);
            return Content(hash);
        }*/

    }
}
