using Microsoft.AspNetCore.Mvc;

namespace FleetManagement.Controllers
{
    public class PaymentsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
