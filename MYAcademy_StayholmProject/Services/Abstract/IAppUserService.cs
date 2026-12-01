using MYAcademy_StayholmProject.Dtos.AppUserDtos;
using MYAcademy_StayholmProject.Dtos.CategoryDtos;

namespace MYAcademy_StayholmProject.Services.Abstract
{
    public interface IAppUserService
    {
        Task<List<ResultAppUserDto>> GetAllAppusersAsync();

        Task CreateAppUserAsync(CreateAppUserDto createAppUserDto);

        Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto);

        Task DeleteAppUserAsync(string id);

        Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id);



    }
}
