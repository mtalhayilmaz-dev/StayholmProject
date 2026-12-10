using MYAcademy_StayholmProject.Dtos.ReviewDtos;
using MYAcademy_StayholmProject.Services.Concrete;

namespace MYAcademy_StayholmProject.Services.Abstract
{
    public interface IReviewService
    {
        Task<List<ResultReviewDto>> GetAllReviewAsync();

        Task CreateReviewAsync(CreateReviewDto createReviewDto);

        Task UpdateReviewAsync(UpdateReviewDto updateReviewDto);

        Task DeleteReviewAsync(string id);

        Task<GetByIdReviewDto> GetByIdReviewAsync(string id);
    }
}
