using Microsoft.AspNetCore.Mvc;

namespace FleetManagement.Controllers
{
    public class VehiclesController : Controller
    {
        public IActionResult car_options()
        {
            return View();
        }

        public IActionResult van_options()
        {
            return View();
        }

        public IActionResult bus_options()
        {
            return View();
        }
    }
}
