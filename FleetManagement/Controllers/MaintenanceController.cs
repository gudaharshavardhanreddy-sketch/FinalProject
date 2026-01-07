using Microsoft.AspNetCore.Mvc;

namespace FleetManagement.Controllers
{
    public class MaintenanceController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
