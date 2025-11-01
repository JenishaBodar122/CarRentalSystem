using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarRentalSystem.Data;
using CarRentalSystem.Models;
using CarRentalSystem.Helpers;

namespace CarRentalSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AdminController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // Check if user is admin
        private bool IsAdmin()
        {
            return HttpContext.Session.IsAdmin();
        }

        // GET: Admin/Index
        public IActionResult Index()
        {
            if (!HttpContext.Session.IsLoggedIn())
            {
                TempData["ErrorMessage"] = "Please login to access this page.";
                return RedirectToAction("Login", "Account");
            }
            
            if (!IsAdmin())
            {
                TempData["ErrorMessage"] = "Access denied. Admin privileges required.";
                return RedirectToAction("Index", "Home");
            }

            ViewBag.TotalCars = _context.Cars.Count();
            ViewBag.AvailableCars = _context.Cars.Count(c => c.Availability);
            ViewBag.TotalBookings = _context.Bookings.Count();
            ViewBag.ActiveBookings = _context.Bookings.Count(b => b.Status == "Confirmed");
            ViewBag.TotalUsers = _context.Users.Count(u => u.Role == "User");
            ViewBag.TotalRevenue = _context.Bookings
                .Where(b => b.Status == "Confirmed" || b.Status == "Completed")
                .Sum(b => (decimal?)b.TotalPrice) ?? 0;

            var recentBookings = _context.Bookings
                .Include(b => b.Car)
                .Include(b => b.User)
                .OrderByDescending(b => b.CreatedAt)
                .Take(5)
                .ToList();

            return View(recentBookings);
        }

        // GET: Admin/Cars
        public IActionResult Cars()
        {
            if (!HttpContext.Session.IsLoggedIn())
            {
                TempData["ErrorMessage"] = "Please login to access this page.";
                return RedirectToAction("Login", "Account");
            }
            
            if (!IsAdmin())
            {
                TempData["ErrorMessage"] = "Access denied. Admin privileges required.";
                return RedirectToAction("Index", "Home");
            }

            var cars = _context.Cars.OrderBy(c => c.Brand).ToList();
            return View(cars);
        }

        // GET: Admin/CreateCar
        public IActionResult CreateCar()
        {
            if (!HttpContext.Session.IsLoggedIn())
            {
                TempData["ErrorMessage"] = "Please login to access this page.";
                return RedirectToAction("Login", "Account");
            }
            
            if (!IsAdmin())
            {
                TempData["ErrorMessage"] = "Access denied. Admin privileges required.";
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        // POST: Admin/CreateCar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCar(Car car, IFormFile? imageFile)
        {
            if (!HttpContext.Session.IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }
            
            if (!IsAdmin())
            {
                return RedirectToAction("Index", "Home");
            }

            if (ModelState.IsValid)
            {
                // Handle image upload
                if (imageFile != null && imageFile.Length > 0)
                {
                    // Validate file size (5MB max)
                    if (imageFile.Length > 5 * 1024 * 1024)
                    {
                        TempData["ErrorMessage"] = "Image file size must be less than 5MB";
                        return View(car);
                    }

                    // Validate file type
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var fileExtension = Path.GetExtension(imageFile.FileName).ToLower();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        TempData["ErrorMessage"] = "Only JPG, PNG, and GIF images are allowed";
                        return View(car);
                    }

                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "cars");
                    Directory.CreateDirectory(uploadsFolder);

                    var uniqueFileName = Guid.NewGuid().ToString() + fileExtension;
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(fileStream);
                    }

                    car.ImageUrl = "/images/cars/" + uniqueFileName;
                }
                else
                {
                    car.ImageUrl = "/images/cars/default.jpg";
                }

                car.CreatedAt = DateTime.Now;
                _context.Cars.Add(car);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Car added successfully!";
                return RedirectToAction("Cars");
            }

            return View(car);
        }

        // GET: Admin/EditCar/5
        public IActionResult EditCar(int? id)
        {
            if (!HttpContext.Session.IsLoggedIn())
            {
                TempData["ErrorMessage"] = "Please login to access this page.";
                return RedirectToAction("Login", "Account");
            }
            
            if (!IsAdmin())
            {
                TempData["ErrorMessage"] = "Access denied. Admin privileges required.";
                return RedirectToAction("Index", "Home");
            }

            if (id == null)
            {
                return NotFound();
            }

            var car = _context.Cars.Find(id);
            if (car == null)
            {
                return NotFound();
            }

            return View(car);
        }

        // POST: Admin/EditCar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCar(int id, Car car, IFormFile? imageFile)
        {
            if (!HttpContext.Session.IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }
            
            if (!IsAdmin())
            {
                return RedirectToAction("Index", "Home");
            }

            if (id != car.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingCar = _context.Cars.Find(id);
                if (existingCar == null)
                {
                    return NotFound();
                }

                // Handle image upload
                if (imageFile != null && imageFile.Length > 0)
                {
                    // Validate file size (5MB max)
                    if (imageFile.Length > 5 * 1024 * 1024)
                    {
                        TempData["ErrorMessage"] = "Image file size must be less than 5MB";
                        return View(car);
                    }

                    // Validate file type
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var fileExtension = Path.GetExtension(imageFile.FileName).ToLower();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        TempData["ErrorMessage"] = "Only JPG, PNG, and GIF images are allowed";
                        return View(car);
                    }

                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "cars");
                    Directory.CreateDirectory(uploadsFolder);

                    var uniqueFileName = Guid.NewGuid().ToString() + fileExtension;
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(fileStream);
                    }

                    // Delete old image if it's not the default
                    if (!string.IsNullOrEmpty(existingCar.ImageUrl) && 
                        existingCar.ImageUrl != "/images/cars/default.jpg" && 
                        !existingCar.ImageUrl.StartsWith("http"))
                    {
                        var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, existingCar.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    existingCar.ImageUrl = "/images/cars/" + uniqueFileName;
                }

                existingCar.Brand = car.Brand;
                existingCar.Model = car.Model;
                existingCar.PricePerDay = car.PricePerDay;
                existingCar.Availability = car.Availability;
                existingCar.Type = car.Type;
                existingCar.Year = car.Year;
                existingCar.Description = car.Description;

                _context.SaveChanges();

                TempData["SuccessMessage"] = "Car updated successfully!";
                return RedirectToAction("Cars");
            }

            return View(car);
        }

        // POST: Admin/DeleteCar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteCar(int id)
        {
            if (!HttpContext.Session.IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }
            
            if (!IsAdmin())
            {
                return RedirectToAction("Index", "Home");
            }

            var car = _context.Cars.Find(id);
            if (car == null)
            {
                return NotFound();
            }

            // Check if car has any bookings
            var hasBookings = _context.Bookings.Any(b => b.CarId == id);
            if (hasBookings)
            {
                TempData["ErrorMessage"] = "Cannot delete car with existing bookings";
                return RedirectToAction("Cars");
            }

            _context.Cars.Remove(car);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Car deleted successfully!";
            return RedirectToAction("Cars");
        }

        // GET: Admin/Bookings
        public IActionResult Bookings()
        {
            if (!HttpContext.Session.IsLoggedIn())
            {
                TempData["ErrorMessage"] = "Please login to access this page.";
                return RedirectToAction("Login", "Account");
            }
            
            if (!IsAdmin())
            {
                TempData["ErrorMessage"] = "Access denied. Admin privileges required.";
                return RedirectToAction("Index", "Home");
            }

            var bookings = _context.Bookings
                .Include(b => b.Car)
                .Include(b => b.User)
                .OrderByDescending(b => b.CreatedAt)
                .ToList();

            return View(bookings);
        }

        // GET: Admin/Users
        public IActionResult Users()
        {
            if (!HttpContext.Session.IsLoggedIn())
            {
                TempData["ErrorMessage"] = "Please login to access this page.";
                return RedirectToAction("Login", "Account");
            }
            
            if (!IsAdmin())
            {
                TempData["ErrorMessage"] = "Access denied. Admin privileges required.";
                return RedirectToAction("Index", "Home");
            }

            var users = _context.Users
                .Where(u => u.Role == "User")
                .OrderBy(u => u.Name)
                .ToList();

            return View(users);
        }

        // GET: Admin/Reports
        public IActionResult Reports()
        {
            if (!HttpContext.Session.IsLoggedIn())
            {
                TempData["ErrorMessage"] = "Please login to access this page.";
                return RedirectToAction("Login", "Account");
            }
            
            if (!IsAdmin())
            {
                TempData["ErrorMessage"] = "Access denied. Admin privileges required.";
                return RedirectToAction("Index", "Home");
            }

            var totalRevenue = _context.Bookings
                .Where(b => b.Status == "Confirmed" || b.Status == "Completed")
                .Sum(b => (decimal?)b.TotalPrice) ?? 0;

            var monthlyRevenue = _context.Bookings
                .Where(b => (b.Status == "Confirmed" || b.Status == "Completed") && 
                           b.CreatedAt.Month == DateTime.Now.Month &&
                           b.CreatedAt.Year == DateTime.Now.Year)
                .Sum(b => (decimal?)b.TotalPrice) ?? 0;

            var bookingsByStatus = _context.Bookings
                .GroupBy(b => b.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToList();

            var topCars = _context.Bookings
                .Include(b => b.Car)
                .GroupBy(b => b.Car)
                .Select(g => new { Car = g.Key, BookingCount = g.Count() })
                .OrderByDescending(x => x.BookingCount)
                .Take(5)
                .ToList();

            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.MonthlyRevenue = monthlyRevenue;
            ViewBag.BookingsByStatus = bookingsByStatus;
            ViewBag.TopCars = topCars;

            return View();
        }
    }
}
