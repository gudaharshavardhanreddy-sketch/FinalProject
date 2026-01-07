using Microsoft.AspNetCore.Mvc;

namespace FleetManagement.Controllers
{
    public class TripsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
