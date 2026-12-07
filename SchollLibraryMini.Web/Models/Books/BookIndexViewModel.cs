using SchoolLibraryMini.Services.DTOs.Books;

namespace SchollLibraryMini.Web.Models.Books
{
    public class BookIndexViewModel
    {
        public IReadOnlyList<BookIndexDto> Books = new List<BookIndexDto>();
    }
}
