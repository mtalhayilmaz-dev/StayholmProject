using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MYAcademy_StayholmProject.Dtos.ReviewDtos;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Areas.Admin.Controller
{
    public class CategoryController : global::Microsoft.AspNetCore.Mvc.Controller
    {
        private readonly IReviewService _reviewService;

        private readonly IHouseService _houseService;

        private readonly IAppUserService _appUserService;

        private readonly IMapper _mapper;
        public CategoryController(IReviewService reviewService, IMapper mapper, IHouseService houseService, IAppUserService appUserService)
        {
            _reviewService = reviewService;
            _mapper = mapper;
            _houseService = houseService;
            _appUserService = appUserService;
        }

        public async Task<IActionResult> ReviewList()
        {
            var values = await _reviewService.GetAllReviewAsync();
            return View(values);
        }

        private async Task LoadDropdownsAsync()
        {
            var user = await _appUserService.GetAllAppusersAsync();

            var house = await _houseService.GetAllHouseAsync();

            List<SelectListItem> valueuser = (from x in user.ToList()
                                              select new SelectListItem
                                              {
                                                  Text = x.Name+ " " +x.Surname,
                                                  Value = x.AppUserId.ToString(),
                                              }).ToList();
            ViewBag.users = valueuser;



            List<SelectListItem> valuehouse = (from x in house.ToList()
                                               select new SelectListItem
                                               {
                                                   Text = x.Title,
                                                   Value = x.HouseId.ToString()
                                               }
                                               ).ToList();
            ViewBag.houses = valuehouse;
           

        }

        [HttpPost]
        public async Task<IActionResult> ReviewCreate(CreateReviewDto createReviewDto)
        {
            await _reviewService.CreateReviewAsync(createReviewDto);
            return RedirectToAction("ReviewList");
        }



        public async Task<IActionResult> ReviewRed(string id)
        {
            var values = await _reviewService.GetByIdReviewAsync(id);
            if (values == null)
            {
                return NotFound();
            }

            var updateDto = _mapper.Map<UpdateReviewDto>(values);
           
           

            await _reviewService.UpdateReviewAsync(updateDto);
            return RedirectToAction("ReviewList");
        }







    }
}
