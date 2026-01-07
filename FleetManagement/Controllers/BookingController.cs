using Microsoft.AspNetCore.Mvc;

namespace FleetManagement.Controllers
{
    public class BookingController : Controller
    {
        public IActionResult booking()
        {
            return View();
        }

        public IActionResult vehicle_selection()
        {
            return View();
        }

        public IActionResult trip_confirmation()
        {
            return View();
        }

        public IActionResult past_trips()
        {
            return View();
        }
    }
}
