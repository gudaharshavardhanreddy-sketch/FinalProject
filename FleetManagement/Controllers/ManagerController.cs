using Microsoft.AspNetCore.Mvc;

namespace FleetManagement.Controllers
{
    public class ManagerController : Controller
    {
        public IActionResult manager_dashboard()
        {
            return View();
        }
    }
}
