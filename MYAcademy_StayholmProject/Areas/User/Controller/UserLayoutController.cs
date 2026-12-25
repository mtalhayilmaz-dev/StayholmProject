using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_StayholmProject.Areas.User.Controller
{
    public class UserLayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
