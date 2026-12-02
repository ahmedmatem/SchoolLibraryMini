using AutoMapper;
using SchollLibraryMini.Web.Models.Books;
using SchoolLibraryMini.Services.DTOs.Books;

namespace SchollLibraryMini.Web.Mappings
{
    public class WebProfile : Profile
    {
        public WebProfile()
        {
            CreateMap<BooksCreateDto, BooksCreateViewModel>()
                .ReverseMap();
        }
    }
}
