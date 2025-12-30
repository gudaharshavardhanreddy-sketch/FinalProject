using System.Diagnostics;
using FleetManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace FleetManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // 1. Login Page (This will now be your landing page)
        public IActionResult Index()
        {
            return View();
        }

        // 2. Action for About Us page
        public IActionResult About()
        {
            return View();
        }

        // 3. Action for Contact Us page
        public IActionResult Contact()
        {
            return View();
        }

        // 4. Action for Login page
        public IActionResult Login()
        {
            return View();
        }

        // 5. Customer Dashboard / Booking Page
        public IActionResult Booking()
        {
            return View();
        }

        // 6. Vehicle Selection Page
        public IActionResult VehicleSelection(string source, string destination, string start_date, string end_date)
        {
            return View();
        }

        // Add these placeholders so the "Select" buttons don't crash
        public IActionResult CarOptions() => View();

        public IActionResult TripConfirmation()
        {
            return View();
        }

        public IActionResult PastTrips()
        {
            return View();
        }

        public IActionResult BusOptions()
        {
            return View();
        }

        public IActionResult VanOptions()
        {
            return View();
        }



        // 3. Admin Dashboard
        public IActionResult AdminDashboard()
        {
            return View();
        }

        // 4. Manager Dashboard
        public IActionResult ManagerDashboard()
        {
            return View();
        }

        // 5. Driver Dashboard
        public IActionResult DriverDashboard()
        {
            return View();
        }

        public IActionResult DriverCurrenTrip()
        {
            return View();
        }
        // 6. Registration Page
        public IActionResult Register()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
