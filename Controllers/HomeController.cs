using Microsoft.AspNetCore.Mvc;
using CampusRoomFinder.Models;
using System.Linq;

namespace CampusRoomFinder.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        public HomeController(AppDbContext db) { _db = db; }

        public IActionResult Index() => View();

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string username, string password)
        {
            var user = _db.Users.FirstOrDefault(u => u.Username == username);
            if (user == null) { ModelState.AddModelError("", "Invalid credentials"); return View(); }
            if (!SecurityHelper.VerifyPassword(password, user.PasswordHash, user.PasswordSalt)) { ModelState.AddModelError("", "Invalid credentials"); return View(); }

            Response.Cookies.Append("campus_user", username);
            if (user.IsAdmin) Response.Cookies.Append("is_admin", "1");
            return RedirectToAction("Index", "Dashboard");
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password)) { ModelState.AddModelError("", "Missing fields"); return View(); }
            if (_db.Users.Any(u => u.Username == username)) { ModelState.AddModelError("", "Username taken"); return View(); }

            var (hash, salt) = SecurityHelper.HashPassword(password);
            _db.Users.Add(new User { Username = username, PasswordHash = hash, PasswordSalt = salt, IsAdmin = false });
            _db.SaveChanges();

            // Remove old cookie before setting a new one
            if (Request.Cookies.ContainsKey("campus_user"))
            {
                Response.Cookies.Delete("campus_user");
            }

            // Set new user cookie
            Response.Cookies.Append("campus_user", username);

            Response.Cookies.Append("campus_user", username);
            return RedirectToAction("Index", "Dashboard");
        }

        public IActionResult Logout()
        {
            Response.Cookies.Delete("campus_user");
            Response.Cookies.Delete("is_admin");
            return RedirectToAction("Index");
        }

        public IActionResult Error() => View();
    }
}
