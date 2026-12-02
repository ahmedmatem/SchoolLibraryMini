using Microsoft.EntityFrameworkCore;
using SchoolLibraryMini.Data;
using SchoolLibraryMini.Data.Entities;
using SchoolLibraryMini.Services.Contracts;
using SchoolLibraryMini.Services.DTOs.Books;

namespace SchoolLibraryMini.Services
{
    public class BookService : IBookService
    {
        private readonly LibraryDbContext _db;

        public BookService(LibraryDbContext context)
        {
            _db = context;
        }

        public async Task Create(BooksCreateDto dto)
        {
            var _author = await _db.Authors
                .FirstOrDefaultAsync(a => a.Name == dto.AuthorName);

            if (_author is null)
            {
                _author = new Author
                {
                    AuthorId = Guid.NewGuid(),
                    Name = dto.AuthorName
                };
                _db.Authors.Add(_author);
            }

            var book = new Book
            {
                BookId = Guid.NewGuid(),
                Title = dto.Title,
                ISBN = dto.ISBN,
                PublicationYear = dto.PublicationYear,
                TotalCopies = dto.TotalCopies,
                AuthorId = _author.AuthorId,
                Author = _author
            };

            _db.Books.Add(book);
            await _db.SaveChangesAsync();
        }

        public Task<List<BooksIndexDto>> GetAll()
        {
            return _db.Books
                    .OrderBy(b => b.Title)
                    .Select(b => new BooksIndexDto()
                    {
                        BookId = b.BookId,
                        Title = b.Title,
                        ISBN = b.ISBN,
                        AuthorName = b.Author.Name,
                        PublicationYear = b.PublicationYear
                    })
                    .ToListAsync();
        }

        public Task<bool> IsbnExists(string isbn)
        {
            return _db.Books.AnyAsync(b => b.ISBN == isbn);
        }
    }
}
