using AutoMapper;
using MYAcademy_StayholmProject.Dtos.AppUserDtos;
using MYAcademy_StayholmProject.Dtos.CategoryDtos;
using MYAcademy_StayholmProject.Dtos.HouseDtos;
using MYAcademy_StayholmProject.Dtos.ReviewDtos;
using MYAcademy_StayholmProject.Dtos.RezervationDtos;
using MYAcademy_StayholmProject.Entities;

namespace MYAcademy_StayholmProject.Mapping
{
    public class GeneralMapping : Profile
    {
        //ctor yazdım
        public GeneralMapping()
        {
            //CreateMap<Kaynak, Hedef>();
            //.ReverseMap() → aynı kuralın tersini de ekler, yani CreateCategoryDto'dan Category'ye de çevirebilir.

            CreateMap<Category, CreateCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDto>().ReverseMap();
            CreateMap<Category, ResultCategoryDto>().ReverseMap();
            CreateMap<Category, GetByIdCategoryDto>().ReverseMap();

            CreateMap<Review, CreateReviewDto>().ReverseMap();
            CreateMap<Review, UpdateReviewDto>().ReverseMap();
            CreateMap<Review, ResultReviewDto>().ReverseMap();
            CreateMap<Review, GetByIdReviewDto>().ReverseMap();


            CreateMap<Rezervation, CreateRezervationDto>().ReverseMap();
            CreateMap<Rezervation, UpdateRezervationDto>().ReverseMap();
            CreateMap<Rezervation, GetByIdRezervationDto>().ReverseMap();
            CreateMap<Rezervation, ResultRezervationDto>().ReverseMap();



            CreateMap<AppUser, CreateAppUserDto>().ReverseMap();
            CreateMap<AppUser, UpdateAppUserDto>().ReverseMap();
            CreateMap<AppUser, ResultAppUserDto>().ReverseMap();
            CreateMap<AppUser, GetByIdAppUserDto>().ReverseMap();
            


            CreateMap<House, CreateHouseDto>().ReverseMap();
            CreateMap<House, UpdateHouseDto>().ReverseMap();
            CreateMap<House, ResultHouseDto>().ReverseMap();
            CreateMap<House, GetByIdHouseDto>().ReverseMap();
        }
    }
}
