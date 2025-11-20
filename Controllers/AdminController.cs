using Microsoft.AspNetCore.Mvc;
using CampusRoomFinder.Models;
using System.Linq;

namespace CampusRoomFinder.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;
        public AdminController(AppDbContext db) { _db = db; }

        private bool IsAdmin() => Request.Cookies["is_admin"] == "1";

        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string username, string password)
        {
            var user = _db.Users.FirstOrDefault(u => u.Username == username && u.IsAdmin);
            if (user == null) { ModelState.AddModelError("", "Invalid credentials"); return View(); }
            if (!SecurityHelper.VerifyPassword(password, user.PasswordHash, user.PasswordSalt)) { ModelState.AddModelError("", "Invalid credentials"); return View(); }
            Response.Cookies.Append("campus_user", username);
            Response.Cookies.Append("is_admin", "1");
            return RedirectToAction("Dashboard");
        }

        public IActionResult Dashboard()
        {
            if (!IsAdmin()) return RedirectToAction("Login");
            ViewBag.TotalHostels = _db.Hostels.Count();
            ViewBag.TotalRooms = _db.Rooms.Count();
            ViewBag.ActiveBookings = _db.Bookings.Count();
            return View(_db.Hostels.ToList());
        }

        // Hostels CRUD
        public IActionResult ManageHostels() { if (!IsAdmin()) return RedirectToAction("Login"); return View(_db.Hostels.ToList()); }
        [HttpGet] public IActionResult AddHostel() { if (!IsAdmin()) return RedirectToAction("Login"); return View(); }
        [HttpPost] [ValidateAntiForgeryToken] public IActionResult AddHostel(string name) { if (!IsAdmin()) return RedirectToAction("Login"); if (!string.IsNullOrWhiteSpace(name)) { _db.Hostels.Add(new Hostel { Name = name }); _db.SaveChanges(); } return RedirectToAction("ManageHostels"); }
        [HttpGet] public IActionResult EditHostel(int id) { if (!IsAdmin()) return RedirectToAction("Login"); var h = _db.Hostels.Find(id); return View(h); }
        [HttpPost] [ValidateAntiForgeryToken] public IActionResult EditHostel(int id, string name) { if (!IsAdmin()) return RedirectToAction("Login"); var h = _db.Hostels.Find(id); if (h != null) { h.Name = name; _db.SaveChanges(); } return RedirectToAction("ManageHostels"); }
        [HttpPost] [ValidateAntiForgeryToken] public IActionResult DeleteHostel(int id) { if (!IsAdmin()) return RedirectToAction("Login"); var h = _db.Hostels.Find(id); if (h != null) { _db.Hostels.Remove(h); _db.SaveChanges(); } return RedirectToAction("ManageHostels"); }

        // Rooms CRUD
        public IActionResult ManageRooms(int hostelId) { if (!IsAdmin()) return RedirectToAction("Login"); ViewBag.HostelId = hostelId; return View(_db.Rooms.Where(r => r.HostelId == hostelId).ToList()); }
        [HttpGet] public IActionResult AddRoom(int hostelId) { if (!IsAdmin()) return RedirectToAction("Login"); ViewBag.HostelId = hostelId; return View(); }
        [HttpPost] [ValidateAntiForgeryToken] public IActionResult AddRoom(int hostelId, string number) { if (!IsAdmin()) return RedirectToAction("Login"); if (!string.IsNullOrWhiteSpace(number)) { _db.Rooms.Add(new Room { HostelId = hostelId, Number = number }); _db.SaveChanges(); } return RedirectToAction("ManageRooms", new { hostelId }); }
        [HttpGet] public IActionResult EditRoom(int id) { if (!IsAdmin()) return RedirectToAction("Login"); var r = _db.Rooms.Find(id); return View(r); }
        [HttpPost] [ValidateAntiForgeryToken] public IActionResult EditRoom(int id, string number) { if (!IsAdmin()) return RedirectToAction("Login"); var r = _db.Rooms.Find(id); if (r != null) { r.Number = number; _db.SaveChanges(); } return RedirectToAction("ManageRooms", new { hostelId = r?.HostelId }); }
        [HttpPost] [ValidateAntiForgeryToken] public IActionResult DeleteRoom(int id) { if (!IsAdmin()) return RedirectToAction("Login"); var r = _db.Rooms.Find(id); var hid = r?.HostelId ?? 0; if (r != null) { _db.Rooms.Remove(r); _db.SaveChanges(); } return RedirectToAction("ManageRooms", new { hostelId = hid }); }

        public IActionResult Bookings() { if (!IsAdmin()) return RedirectToAction("Login"); return View(_db.Bookings.ToList()); }
    }
}
