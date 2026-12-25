using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_StayholmProject.Controllers
{
    public class AppUserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
