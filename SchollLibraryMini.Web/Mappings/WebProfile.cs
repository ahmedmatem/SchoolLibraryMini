using AutoMapper;
using SchollLibraryMini.Web.Models.Books;
using SchoolLibraryMini.Services.DTOs.Books;

namespace SchollLibraryMini.Web.Mappings
{
    public class WebProfile : Profile
    {
        public WebProfile()
        {
            CreateMap<BookCreateDto, BookCreateViewModel>()
                .ReverseMap();
            CreateMap<BookEditDto, BookEditViewModel>()
                .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.AuthorName))
                .ReverseMap();
        }
    }
}
