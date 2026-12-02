using SchoolLibraryMini.Services.DTOs.Books;

namespace SchoolLibraryMini.Services.Contracts
{
    public interface IBookService
    {
        Task<List<BooksIndexDto>> GetAll();

        Task Create(BooksCreateDto bookDto);

        Task<bool> IsbnExists(string isbn);
    }
}
