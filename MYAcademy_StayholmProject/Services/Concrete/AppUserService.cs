using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_StayholmProject.Dtos.AppUserDtos;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Services.Abstract;
using MYAcademy_StayholmProject.Settings;

namespace MYAcademy_StayholmProject.Services.Concrete
{
    public class AppUserService : IAppUserService
    {
        private readonly IMongoCollection<AppUser> _appuserCollection;
        private readonly IMapper _mapper;

        public AppUserService(IMapper mapper, IOptions<DataBaseSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _appuserCollection = mongoDatabase.GetCollection<AppUser>(mongoDbSettings.Value.AppUserCollectionName);
            _mapper = mapper;
        }

        public async Task CreateAppUserAsync(CreateAppUserDto createAppUserDto)
        {
            var value = _mapper.Map<AppUser>(createAppUserDto);
            await _appuserCollection.InsertOneAsync(value);
        }

        public async Task DeleteAppUserAsync(string id)
        {
            await _appuserCollection.DeleteOneAsync(x => x.AppUserId == id);
        }

        public async Task<List<ResultAppUserDto>> GetAllAppusersAsync()
        {
            var value = await _appuserCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultAppUserDto>>(value);
        }

        public async Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id)
        {
            var values = await _appuserCollection.Find(x => x.AppUserId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdAppUserDto>(values);
        }

        public async Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto)
        {
            var values = _mapper.Map<AppUser>(updateAppUserDto);
            await _appuserCollection.FindOneAndReplaceAsync(x => x.AppUserId == updateAppUserDto.AppUserId, values);
        }
    }
}