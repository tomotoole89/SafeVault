using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SafeVault.Models;
using SafeVault.Services;

namespace SafeVault.Controllers
{
    public class UserController : Controller
    {
        private readonly InputValidator _validator; 
        private readonly UserRepository _repo;

        public UserController(InputValidator validator, UserRepository repo) 
        { 
            _validator = validator; 
            _repo = repo; 
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Submit()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Submit(UserInput input)
        {
            try
            {
                // Validate username + email
                _validator.Validate(input);

                // Additional XSS protection (Activity 3 requirement)
                if (!_validator.IsSafeText(input.Username) ||
                    !_validator.IsSafeText(input.Email))
                {
                    return BadRequest("Invalid characters detected.");
                }

                _repo.AddUser(input);
                return Content("User saved successfully");
            }
            catch
            {
                // Do NOT expose internal error messages
                return BadRequest("An error occurred while saving the user.");
            }
        }


    }

}
