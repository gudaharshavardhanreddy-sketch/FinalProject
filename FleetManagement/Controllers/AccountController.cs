using Microsoft.AspNetCore.Mvc;

namespace FleetManagement.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult login()
        {
            return View();
        }

        public IActionResult register()
        {
            return View();
        }
    }
}
