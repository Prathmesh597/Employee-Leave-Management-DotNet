using Microsoft.AspNetCore.Mvc;

namespace LeaveManagementSystem.Areas.Manager.Controllers
{
    [Area("Manager")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
