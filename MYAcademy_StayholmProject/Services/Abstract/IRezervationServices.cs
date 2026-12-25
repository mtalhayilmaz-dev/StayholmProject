using MYAcademy_StayholmProject.Dtos.RezervationDtos;

namespace MYAcademy_StayholmProject.Services.Abstract
{
    public interface IRezervationServices
    {
        Task<List<ResultRezervationDto>> GetAllRezervationAsync();

        Task CreateRezervationAsync(CreateRezervationDto createRezervationDto);

        Task UpdateRezervationAsync(UpdateRezervationDto updateRezervationDto);

        Task DeleteRezervationAsync(string id);

        Task<GetByIdRezervationDto> GetByIdRezervationAsync(string id);
    }
}