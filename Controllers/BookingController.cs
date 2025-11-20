using Microsoft.AspNetCore.Mvc;
using CampusRoomFinder.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace CampusRoomFinder.Controllers
{
    public class BookingController : Controller
    {
        private readonly AppDbContext _db;
        private static readonly TimeSpan HoldDuration = TimeSpan.FromHours(24);

        public BookingController(AppDbContext db) { _db = db; }

        public IActionResult Rooms(int id)
        {
            var user = Request.Cookies["campus_user"];
            if (string.IsNullOrEmpty(user)) return RedirectToAction("Login", "Home");

            var rooms = _db.Rooms.Include(r => r.Hostel).Where(r => r.HostelId == id).ToList();
            var cutoff = DateTime.UtcNow - HoldDuration;
            var activeBookings = _db.Bookings.Where(b => b.CreatedAtUtc >= cutoff).ToList();

            var model = rooms.Select(r => new {
                RoomId = r.Id,
                Number = r.Number,
                IsBooked = activeBookings.Any(b => b.RoomId == r.Id),
                BookedBy = activeBookings.FirstOrDefault(b => b.RoomId == r.Id)?.Username
            }).ToList();

            ViewBag.HostelName = _db.Hostels.Find(id)?.Name ?? "Hostel";
            ViewBag.User = user;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Book(int roomId)
        {
            var user = Request.Cookies["campus_user"];
            if (string.IsNullOrEmpty(user)) return RedirectToAction("Login", "Home");

            var cutoff = DateTime.UtcNow - HoldDuration;
            var expired = _db.Bookings.Where(b => b.CreatedAtUtc < cutoff).ToList();
            if (expired.Any())
            {
                _db.Bookings.RemoveRange(expired);
                _db.SaveChanges();
            }

            var active = _db.Bookings.Any(b => b.RoomId == roomId && b.CreatedAtUtc >= cutoff);
            if (active) return RedirectToAction("Rooms", new { id = _db.Rooms.Find(roomId)?.HostelId });

            _db.Bookings.Add(new Booking { RoomId = roomId, Username = user, CreatedAtUtc = DateTime.UtcNow });
            _db.SaveChanges();
            return RedirectToAction("Rooms", new { id = _db.Rooms.Find(roomId)?.HostelId });
        }

        public IActionResult MyBookings()
        {
            var user = Request.Cookies["campus_user"];
            if (string.IsNullOrEmpty(user)) return RedirectToAction("Login", "Home");
            var cutoff = DateTime.UtcNow - HoldDuration;
            var bookings = _db.Bookings.Where(b => b.Username == user && b.CreatedAtUtc >= cutoff).ToList();
            return View(bookings);
        }
    }
}
