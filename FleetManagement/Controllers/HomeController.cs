using Microsoft.AspNetCore.Mvc;

namespace FleetManagement.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult home()
        {
            return View();
        }

        public IActionResult about()
        {
            ViewData["Message"] = "Your application description page.";
            return View();
        }
    }
}
