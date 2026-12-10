using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.ViewComponents.ReviewViewComponents
{
    public class _ReviewListComponentPartial : ViewComponent
    {
        private readonly IReviewService _reviewService;

        public _ReviewListComponentPartial(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public async Task< IViewComponentResult> InvokeAsync()
        {
            var value = await _reviewService.GetAllReviewAsync();
            return View(value);
        }
    }
}
