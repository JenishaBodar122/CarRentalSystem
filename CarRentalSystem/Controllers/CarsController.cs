using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarRentalSystem.Data;
using CarRentalSystem.Models;
using CarRentalSystem.Helpers;

namespace CarRentalSystem.Controllers
{
    public class CarsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CarsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Cars
        public IActionResult Index(string searchTerm, string type, decimal? minPrice, decimal? maxPrice)
        {
            var carsQuery = _context.Cars.AsQueryable();

            // Search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                carsQuery = carsQuery.Where(c => 
                    c.Brand.Contains(searchTerm) || 
                    c.Model.Contains(searchTerm) ||
                    (c.Description != null && c.Description.Contains(searchTerm)));
            }

            // Type filter
            if (!string.IsNullOrEmpty(type))
            {
                carsQuery = carsQuery.Where(c => c.Type == type);
            }

            // Price filter
            if (minPrice.HasValue)
            {
                carsQuery = carsQuery.Where(c => c.PricePerDay >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                carsQuery = carsQuery.Where(c => c.PricePerDay <= maxPrice.Value);
            }

            var cars = carsQuery.OrderBy(c => c.Brand).ToList();

            ViewBag.SearchTerm = searchTerm;
            ViewBag.Type = type;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.CarTypes = _context.Cars.Select(c => c.Type).Distinct().ToList();

            return View(cars);
        }

        // GET: Cars/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var car = _context.Cars.FirstOrDefault(c => c.Id == id);
            if (car == null)
            {
                return NotFound();
            }

            return View(car);
        }

        // GET: Cars/Book/5
        public IActionResult Book(int? id)
        {
            if (!HttpContext.Session.IsLoggedIn())
            {
                TempData["ErrorMessage"] = "Please login to book a car";
                return RedirectToAction("Login", "Account");
            }

            if (id == null)
            {
                return NotFound();
            }

            var car = _context.Cars.FirstOrDefault(c => c.Id == id);
            if (car == null)
            {
                return NotFound();
            }

            if (!car.Availability)
            {
                TempData["ErrorMessage"] = "This car is currently not available";
                return RedirectToAction("Index");
            }

            ViewBag.Car = car;
            return View(new Booking { CarId = car.Id });
        }
    }
}
