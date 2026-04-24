using AutoMapper;
using FinancialPlatform.Admin.Data;
using FinancialPlatform.Admin.Models.User;

namespace FinancialPlatform.Admin.Configurations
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

            // CreateMap<ApplicationUser, EmailRegisterDto>().ReverseMap();

        }
    }
}
