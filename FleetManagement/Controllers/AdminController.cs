using Microsoft.AspNetCore.Mvc;

namespace FleetManagement.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult admin_dashboard()
        {
            return View();
        }
    }
}
