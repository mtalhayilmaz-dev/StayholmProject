using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.Dtos.AppUserDtos;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Areas.Admin.Controllers
{
    [Area("Admin")]

    public class AppUserController : global::Microsoft.AspNetCore.Mvc.Controller
    {
        private readonly IAppUserService _appUserService;
        private readonly IMapper _mapper;

        public AppUserController(IAppUserService appUserService, IMapper mapper)
        {
            _appUserService = appUserService;
            _mapper = mapper;
        }

        public async Task<IActionResult> AppUserList()
        {
            var values = await _appUserService.GetAllAppusersAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult AppUserCreate()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AppUserCreate(CreateAppUserDto createAppUserDto)
        {
            await _appUserService.CreateAppUserAsync(createAppUserDto);
            return RedirectToAction("AppUserList");
        }


        [HttpGet]
        public async Task<IActionResult> AppUserUpdate(string id)
        {
            var user = await _appUserService.GetByIdAppUserAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            var appuser = _mapper.Map<AppUser>(user);
            var updateDto = _mapper.Map<UpdateAppUserDto>(appuser);
            updateDto.AppUserId = id;

            return View(updateDto);
        }


        [HttpPost]
        public async Task<IActionResult> AppUserUpdate(UpdateAppUserDto updateAppUserDto)
        {
            await _appUserService.UpdateAppUserAsync(updateAppUserDto);
            return RedirectToAction("AppUserList");
        }


        [HttpPost]
        public IActionResult AppUserDelete(string id)
        {
            var values = _appUserService.DeleteAppUserAsync(id);
            return RedirectToAction("AppUserList");
        }




        [HttpPost]
        public async Task<IActionResult> AppUserActive(string id)
        {
            var values = await _appUserService.GetByIdAppUserAsync(id);
            if (values == null)
            {
                ModelState.AddModelError("", "Böyle bir kullanıcı yok");
            }

            var updateDto = _mapper.Map<UpdateAppUserDto>(values);
            updateDto.IsActive = true;

            await _appUserService.UpdateAppUserAsync(updateDto);
            return RedirectToAction("AppUserList");
        }



        [HttpPost]
        public async Task<IActionResult> AppUserPasive(string id)
        {
            var values = await _appUserService.GetByIdAppUserAsync(id);
            if(values == null)
            {
                ModelState.AddModelError("","Kişi bulunamadı");
            }
            
            var updateDto = _mapper.Map<UpdateAppUserDto>(values);
            updateDto.IsActive = false;
            
            await _appUserService.UpdateAppUserAsync(updateDto);
            return RedirectToAction("AppUserList");
        }


    }
}
