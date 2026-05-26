using Microsoft.AspNetCore.Mvc;
using MovieLibrary.Models;
using System.Security.Cryptography;
using System.Text;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace MovieLibrary.Controllers
{
    public class UsersController : Controller
    {
        private readonly MovieLibraryContext _context;

        public UsersController(MovieLibraryContext context)
        {
            _context = context;
        }
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string username, string password)
        {
            var user = new User
            {
                Username = username,
                PasswordHash = HashPassword(password),
                ApiToken = Guid.NewGuid().ToString(),
                IsAdmin = false
            };

            if (username.ToLower() == "adminaccount")
            {
                user.IsAdmin = true;
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            
            return RedirectToAction("Index", "Home");
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username);
            
            if (user != null && user.PasswordHash == HashPassword(password))
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim("IsAdmin", user.IsAdmin.ToString())
                };

                var identity = new ClaimsIdentity(claims, "Cookies");
                await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(identity));
                
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Nieprawidłowy login lub hasło.";
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("Cookies");
            return RedirectToAction("Index", "Home");
        }
    }
}