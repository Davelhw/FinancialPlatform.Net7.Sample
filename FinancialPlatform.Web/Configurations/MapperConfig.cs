using AutoMapper;
using FinancialPlatform.Web.Data;
using FinancialPlatform.Web.Dtos;
using FinancialPlatform.Web.Models;

namespace FinancialPlatform.Web.Configurations
{
    public class MapperConfig : Profile
    {
        public MapperConfig()
        {
            //CreateMap<AuthorReadOnlyDto, Author>().ReverseMap();
            //CreateMap<AuthorDetailsDto, Author>().ReverseMap();
            //CreateMap<AuthorCreateDto, Author>().ReverseMap();
            //CreateMap<AuthorUpdateDto, Author>().ReverseMap();

            //CreateMap<BookCreateDto, Book>().ReverseMap();
            //CreateMap<BookUpdateDto, Book>().ReverseMap();
            //CreateMap<Book, BookReadOnlyDto>()
            //    .ForMember(q => q.AuthorName, d => d.MapFrom(map => $"{map.Author.FirstName} {map.Author.LastName}"))
            //    .ReverseMap();

            //CreateMap<Book, BookDetailsDto>()
            //    .ForMember(q => q.AuthorName, d => d.MapFrom(map => $"{map.Author.FirstName} {map.Author.LastName}"))
            //    .ReverseMap();

            //CreateMap<ApplicationUser, EmailRegisterDto>().ReverseMap();
            CreateMap<MerchantTopUpDetailsDto, MerchantTopUpRequestDataModel>().ReverseMap();

        }
    }
}
