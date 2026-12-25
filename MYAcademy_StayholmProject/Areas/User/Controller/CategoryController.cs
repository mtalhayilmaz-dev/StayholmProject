using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_StayholmProject.Areas.User.Controller
{

    [Area("User")]
    
    public class CategoryController : global::Microsoft.AspNetCore.Mvc.Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
