using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Areas.User.Controllers
{
    [Area("User")]
    public class HouseController : global::Microsoft.AspNetCore.Mvc.Controller
    {
        private readonly IHouseService _houseService;

        public HouseController(IHouseService houseService)
        {
            _houseService = houseService;
        }

        [HttpGet]
        public async Task<IActionResult> HouseList()
        {
            var houses = await _houseService.GetAllHouseAsync();
            var activeHouse = houses.Where(x => x.IsActive == true);
            return View(activeHouse);
        }
    }
}