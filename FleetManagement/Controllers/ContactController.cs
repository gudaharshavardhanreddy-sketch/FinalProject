using Microsoft.AspNetCore.Mvc;

namespace FleetManagement.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult contact()
        {
            return View();
        }
    }
}
