using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.Dtos.RezervationDtos;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Controllers
{
    public class RezervationController : Controller
    {
        private readonly IRezervationServices _rezervationServices;

        public RezervationController(IRezervationServices rezervationServices)
        {
            _rezervationServices = rezervationServices;
        }

        public async Task<IActionResult> RezervationList()
        {
            var values = await _rezervationServices.GetAllRezervationAsync();
            return View(values);
        }


        [HttpGet]
        public IActionResult CreateRezervation()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateRezervation(CreateRezervationDto createRezervationDto)
        {
            await _rezervationServices.CreateRezervationAsync(createRezervationDto);
            return RedirectToAction("RezervationList");
        }



    }

}
