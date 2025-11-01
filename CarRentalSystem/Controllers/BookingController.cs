using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarRentalSystem.Data;
using CarRentalSystem.Models;
using CarRentalSystem.Helpers;

namespace CarRentalSystem.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: Booking/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Booking model)
        {
            if (!HttpContext.Session.IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            var car = _context.Cars.Find(model.CarId);
            if (car == null || !car.Availability)
            {
                TempData["ErrorMessage"] = "Car is not available";
                return RedirectToAction("Index", "Cars");
            }

            // Validate dates
            if (model.StartDate < DateTime.Today)
            {
                TempData["ErrorMessage"] = "Start date cannot be in the past";
                return RedirectToAction("Book", "Cars", new { id = model.CarId });
            }

            if (model.EndDate <= model.StartDate)
            {
                TempData["ErrorMessage"] = "End date must be after start date";
                return RedirectToAction("Book", "Cars", new { id = model.CarId });
            }

            // Check if car is already booked for these dates
            var existingBooking = _context.Bookings
                .Where(b => b.CarId == model.CarId && 
                           b.Status != "Cancelled" &&
                           ((b.StartDate <= model.StartDate && b.EndDate >= model.StartDate) ||
                            (b.StartDate <= model.EndDate && b.EndDate >= model.EndDate) ||
                            (b.StartDate >= model.StartDate && b.EndDate <= model.EndDate)))
                .FirstOrDefault();

            if (existingBooking != null)
            {
                TempData["ErrorMessage"] = "Car is already booked for these dates";
                return RedirectToAction("Book", "Cars", new { id = model.CarId });
            }

            // Calculate total price
            var days = (model.EndDate - model.StartDate).Days;
            model.TotalPrice = days * car.PricePerDay;
            model.UserId = HttpContext.Session.GetUserId();
            model.Status = "Confirmed";
            model.CreatedAt = DateTime.Now;

            _context.Bookings.Add(model);
            _context.SaveChanges();

            TempData["SuccessMessage"] = $"Booking confirmed! Total: ${model.TotalPrice:F2}";
            return RedirectToAction("MyBookings");
        }

        // GET: Booking/MyBookings
        public IActionResult MyBookings()
        {
            if (!HttpContext.Session.IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = HttpContext.Session.GetUserId();
            var bookings = _context.Bookings
                .Include(b => b.Car)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .ToList();

            return View(bookings);
        }

        // POST: Booking/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(int id)
        {
            if (!HttpContext.Session.IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = HttpContext.Session.GetUserId();
            var booking = _context.Bookings
                .Include(b => b.Car)
                .FirstOrDefault(b => b.Id == id && b.UserId == userId);

            if (booking == null)
            {
                return NotFound();
            }

            if (booking.Status == "Cancelled")
            {
                TempData["ErrorMessage"] = "Booking is already cancelled";
                return RedirectToAction("MyBookings");
            }

            if (booking.StartDate <= DateTime.Today)
            {
                TempData["ErrorMessage"] = "Cannot cancel ongoing or past bookings";
                return RedirectToAction("MyBookings");
            }

            booking.Status = "Cancelled";
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Booking cancelled successfully";
            return RedirectToAction("MyBookings");
        }

        // GET: Booking/Details/5
        public IActionResult Details(int? id)
        {
            if (!HttpContext.Session.IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            if (id == null)
            {
                return NotFound();
            }

            var userId = HttpContext.Session.GetUserId();
            var isAdmin = HttpContext.Session.IsAdmin();

            var booking = _context.Bookings
                .Include(b => b.Car)
                .Include(b => b.User)
                .FirstOrDefault(b => b.Id == id);

            if (booking == null)
            {
                return NotFound();
            }

            // Users can only view their own bookings, admins can view all
            if (!isAdmin && booking.UserId != userId)
            {
                return Forbid();
            }

            return View(booking);
        }
    }
}
