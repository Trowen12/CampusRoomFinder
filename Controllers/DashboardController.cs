using Microsoft.AspNetCore.Mvc;
using CampusRoomFinder.Models;
using System.Linq;

namespace CampusRoomFinder.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _db;
        public DashboardController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            var user = Request.Cookies["campus_user"];
            if (string.IsNullOrEmpty(user)) return RedirectToAction("Login", "Home");
            ViewBag.User = user;
            var hostels = _db.Hostels.ToList();
            return View(hostels);
        }
    }
}
