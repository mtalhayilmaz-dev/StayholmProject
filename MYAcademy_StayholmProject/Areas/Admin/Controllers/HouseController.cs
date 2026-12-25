using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.Dtos.HouseDtos;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Areas.Admin.Controllers
{
    [Area("Admin")]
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
            var value = await _houseService.GetAllHouseAsync();
            return View(value);
        }

        [HttpGet]
        public IActionResult HouseCreate()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> HouseCreate(CreateHouseDto createHouseDto)
        {
            await _houseService.CreateHouseAsync(createHouseDto);
            return RedirectToAction("HouseList");
        }

        [HttpGet]
        public async Task<IActionResult> HouseUpdate()
        {
            return View();
        }

        
        [HttpPost]
        public async Task<IActionResult> HouseUpdate(UpdateHouseDto updateHouseDto)
        {
            if (!ModelState.IsValid)
            {
                return View(updateHouseDto);
            }

            await _houseService.UpdateHouseAsync(updateHouseDto);
            return RedirectToAction("HouseList");
        }

        [HttpPost]
        public async Task<IActionResult> HouseDelete(string id)
        {
            await _houseService.DeleteHouseAsync(id);
            return RedirectToAction("HouseList");
        }
    }
}