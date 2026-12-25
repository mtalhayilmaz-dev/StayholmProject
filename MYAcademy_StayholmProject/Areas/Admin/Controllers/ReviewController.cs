using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MYAcademy_StayholmProject.Dtos.ReviewDtos;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ReviewController : global::Microsoft.AspNetCore.Mvc.Controller
    {
        private readonly IReviewService _reviewService;

        private readonly IHouseService _houseService;

        private readonly IAppUserService _appUserService;

        private readonly IMapper _mapper;

        public ReviewController(IReviewService reviewService, IMapper mapper, IHouseService houseService, IAppUserService appUserService)
        {
            _reviewService = reviewService;
            _mapper = mapper;
            _houseService = houseService;
            _appUserService = appUserService;
        }

        [HttpGet]
        public async Task<IActionResult> ReviewList()
        {
            var values = await _reviewService.GetAllReviewAsync();
            return View(values);
        }

        private async Task LoadDropdownsAsync()
        {
            var user = await _appUserService.GetAllAppusersAsync();

            var house = await _houseService.GetAllHouseAsync();

            List<SelectListItem> valueuser = (from x in user
                                              select new SelectListItem
                                              {
                                                  Text = x.Name + " " + x.Surname,
                                                  Value = x.AppUserId.ToString()
                                              }).ToList();

            ViewBag.users = valueuser;

            List<SelectListItem> valuehouse = (from x in house
                                               select new SelectListItem
                                               {
                                                   Text = x.Title,
                                                   Value = x.HouseId.ToString()
                                               }).ToList();

            ViewBag.houses = valuehouse;
        }

        [HttpGet]
        public async Task<IActionResult> ReviewCreate()
        {
            await LoadDropdownsAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ReviewCreate(CreateReviewDto createReviewDto)
        {
            await _reviewService.CreateReviewAsync(createReviewDto);
            return RedirectToAction("ReviewList");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReviewDelete(string id)
        {
            var values = await _reviewService.GetByIdReviewAsync(id);

            if (values == null)
            {
                return NotFound();
            }

            await _reviewService.DeleteReviewAsync(id);
            return RedirectToAction("ReviewList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReviewRed(string id)
        {
            var values = await _reviewService.GetByIdReviewAsync(id);

            if (values == null)
            {
                return NotFound();
            }

            var review = _mapper.Map<Review>(values);
            var updateDto = _mapper.Map<UpdateReviewDto>(review);

            updateDto.Status = "Reddedildi";

            await _reviewService.UpdateReviewAsync(updateDto);

            return RedirectToAction("ReviewList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReviewOk(string id)
        {
            var values = await _reviewService.GetByIdReviewAsync(id);

            if (values == null)
            {
                return NotFound();
            }

            var review = _mapper.Map<Review>(values);
            var updateDto = _mapper.Map<UpdateReviewDto>(review);

            updateDto.Status = "Onaylandı";

            await _reviewService.UpdateReviewAsync(updateDto);

            return RedirectToAction("ReviewList");
        }

       

    }
}