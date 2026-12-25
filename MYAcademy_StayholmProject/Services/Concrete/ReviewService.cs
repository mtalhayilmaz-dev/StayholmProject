using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_StayholmProject.Dtos.ReviewDtos;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Services.Abstract;
using MYAcademy_StayholmProject.Settings;

namespace MYAcademy_StayholmProject.Services.Concrete
{
    public class ReviewService : IReviewService
    {
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMapper _mapper;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        public ReviewService(IMapper mapper, IOptions<DataBaseSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _reviewCollection = mongoDatabase.GetCollection<Review>(mongoDbSettings.Value.ReviewCollectionName);
            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _appUserCollection = mongoDatabase.GetCollection<AppUser>(mongoDbSettings.Value.AppUserCollectionName);
            _mapper = mapper;
        }

        public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
        {
            var values = _mapper.Map<Review>(createReviewDto);
            values.Status = "Beklemede";
            values.CreatedDate = DateTime.UtcNow;
            await _reviewCollection.InsertOneAsync(values);
        }

        public async Task DeleteReviewAsync(string id)
        {
            await _reviewCollection.DeleteOneAsync(x => x.ReviewId == id);
        }

        public async Task<List<ResultReviewDto>> GetAllReviewAsync()
        {
            // 1. MongoDB'den bütün yorumları getiriyoruz.
            var values = await _reviewCollection
                .Find(x => true)
                .ToListAsync();

            // 2. Yorum yapan kullanıcıların ID'lerini alıyoruz.
            // Distinct ile tekrar eden ID'leri kaldırıyoruz.
            var userIds = values
                .Select(x => x.AppUserId)
                .Distinct()
                .ToList();

            // 3. Yorum yapılan konaklamaların ID'lerini alıyoruz.
            var houseIds = values
                .Select(x => x.HouseId)
                .Distinct()
                .ToList();

            // 4. Sadece yorum yapan kullanıcıları getiriyoruz.
            var users = await _appUserCollection
                .Find(Builders<AppUser>.Filter.In(x => x.AppUserId, userIds))
                .ToListAsync();

            // 5. Sadece yorum yapılan konaklamaları getiriyoruz.
            var houses = await _houseCollection
                .Find(Builders<House>.Filter.In(x => x.HouseId, houseIds))
                .ToListAsync();

            // 6. Kullanıcıları Dictionary yapısına dönüştürüyoruz.
            // Key = AppUserId, Value = AppUser nesnesi
            var userDictionary = users.ToDictionary(x => x.AppUserId);

            // 7. Konaklamaları Dictionary yapısına dönüştürüyoruz.
            // Key = HouseId, Value = House nesnesi
            var houseDictionary = houses.ToDictionary(x => x.HouseId);

            // 8. Entity listesini DTO listesine dönüştürüyoruz.
            var result = _mapper.Map<List<ResultReviewDto>>(values);

            // 9. Yorumları tek tek dolaşıyoruz.
            foreach (var item in result)
            {
                // Kullanıcı bilgilerini eşleştiriyoruz.
                if (userDictionary.TryGetValue(item.AppUserId, out var user))
                {
                    item.UserFullName = user.Name + " " + user.Surname;
                    item.UserImageUrl = user.ProfileImageUrl;
                }
                else
                {
                    item.UserFullName = "Kullanıcı bulunamadı";
                }

                // Konaklama bilgilerini eşleştiriyoruz.
                if (houseDictionary.TryGetValue(item.HouseId, out var house))
                {
                    item.HouseTitle = house.Title;
                }
                else
                {
                    item.HouseTitle = "Konaklama bulunamadı";
                }
            }

            // 10. Birleştirilmiş verileri döndürüyoruz.
            return result;
        }
        public async Task<GetByIdReviewDto> GetByIdReviewAsync(string id)
        {
            var values = await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdReviewDto>(values);
        }

        public async Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
        {
            var value = _mapper.Map<Review>(updateReviewDto);
            await _reviewCollection.FindOneAndReplaceAsync(x => x.ReviewId == updateReviewDto.ReviewId, value);
        }

      
    }
}