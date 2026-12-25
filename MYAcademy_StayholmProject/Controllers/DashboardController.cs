using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_StayholmProject.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
