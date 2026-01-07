using Microsoft.AspNetCore.Mvc;

namespace FleetManagement.Controllers
{
    public class FuelController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
