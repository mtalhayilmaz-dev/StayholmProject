using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_StayholmProject.Dtos.RezervationDtos;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Services.Abstract;
using MYAcademy_StayholmProject.Settings;

namespace MYAcademy_StayholmProject.Services.Concrete
{
    public class RezervationServices : IRezervationServices
    {
        private readonly IMongoCollection<Rezervation> _rezervationCollection;
        private readonly IMapper _mapper;

        public RezervationServices(IMapper mapper, IOptions<DataBaseSettings> mongoDbSettings)
        {
            var mongoClinet = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabse = mongoClinet.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _rezervationCollection = mongoDatabse.GetCollection<Rezervation>(mongoDbSettings.Value.ReservationCollectionName);
            _mapper = mapper;
        }

        public async Task CreateRezervationAsync(CreateRezervationDto createRezervationDto)
        {
            var value = _mapper.Map<Rezervation>(createRezervationDto);
            await _rezervationCollection.InsertOneAsync(value);
        }

        public async Task DeleteRezervationAsync(string id)
        {
            await _rezervationCollection.DeleteOneAsync(x => x.ReservationId == id);
        }

        public async Task<List<ResultRezervationDto>> GetAllRezervationAsync()
        {
            var values = await _rezervationCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultRezervationDto>>(values);
        }

        public async Task<GetByIdRezervationDto> GetByIdRezervationAsync(string id)
        {
            var value = await _rezervationCollection.Find(x => x.ReservationId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdRezervationDto>(value);
        }

        public async Task UpdateRezervationAsync(UpdateRezervationDto updateRezervationDto)
        {
            var value = _mapper.Map<Rezervation>(updateRezervationDto);
            await _rezervationCollection.FindOneAndReplaceAsync(x => x.ReservationId == updateRezervationDto.ReservationId, value);
        }
    }
}