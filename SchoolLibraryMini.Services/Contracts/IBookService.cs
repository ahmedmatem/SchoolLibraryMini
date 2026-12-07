using SchoolLibraryMini.Services.DTOs.Books;

namespace SchoolLibraryMini.Services.Contracts
{
    public interface IBookService
    {
        Task<List<BookIndexDto>> GetAllAsync();

        Task CreateAsync(BookCreateDto book);

        Task<bool> IsbnExistsAsync(string isbn);

        Task<bool> UpdateAsync(Guid id, BookEditDto book);

        Task<BookEditDto?> GetByIdAsync(Guid id);

        Task<bool> DeleteAsync(Guid id);
    }
}
