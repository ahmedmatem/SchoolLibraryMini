using SchoolLibraryMini.Services.DTOs.Books;

namespace SchollLibraryMini.Web.Models.Books
{
    public class BooksIndexViewModel
    {
        public IReadOnlyList<BooksIndexDto> Books = new List<BooksIndexDto>();
    }
}
