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

        public async Task CreateAsync(BookCreateDto dto)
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

            var book = new Data.Entities.Book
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

        public async Task<bool> DeleteAsync(Guid id)
        {
            var bookToDelete = await _db.Books
                .FirstOrDefaultAsync(b => b.BookId == id);
            if (bookToDelete is null)
            {
                return false;
            }

            _db.Books.Remove(bookToDelete);
            await _db.SaveChangesAsync();
            return true;
        }

        public Task<List<BookIndexDto>> GetAllAsync()
        {
            return _db.Books
                    .OrderBy(b => b.Title)
                    .Select(b => new BookIndexDto()
                    {
                        BookId = b.BookId,
                        Title = b.Title,
                        ISBN = b.ISBN,
                        AuthorName = b.Author.Name,
                        PublicationYear = b.PublicationYear
                    })
                    .ToListAsync();
        }

        public Task<BookEditDto?> GetByIdAsync(Guid id)
        {
            return _db.Books
                .Where(b => b.BookId == id)
                .Select(b => new BookEditDto()
                {
                    Title = b.Title,
                    AuthorName = b.Author.Name,
                    ISBN = b.ISBN,
                    PublicationYear = b.PublicationYear,
                    TotalCopies = b.TotalCopies
                })
                .FirstOrDefaultAsync();
        }

        public Task<bool> IsbnExistsAsync(string isbn)
        {
            return _db.Books.AnyAsync(b => b.ISBN == isbn);
        }

        public Task UpdateAsync(Guid id, Book book)
        {
            var bookToUpdate = _db.Books
                .FirstOrDefault(b => b.BookId == book.BookId);

            if(bookToUpdate is null)
            {
                throw new ArgumentException("Книгата не е намерена");
            }

            bookToUpdate.Title = book.Title;
            bookToUpdate.ISBN = book.ISBN;
            bookToUpdate.PublicationYear = book.PublicationYear;
            bookToUpdate.TotalCopies = book.TotalCopies;

            return _db.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(Guid id, BookEditDto book)
        {
            var bookToUpdate = _db.Books
                .FirstOrDefault(b => b.BookId == id);
            if(bookToUpdate is null)
            {
                return false;
            }

            if(book.ISBN != bookToUpdate.ISBN && 
                await IsbnExistsAsync(book.ISBN))
            {
                return false;
            }

            bookToUpdate.Title = book.Title;
            bookToUpdate.ISBN = book.ISBN;
            bookToUpdate.PublicationYear = book.PublicationYear;
            bookToUpdate.TotalCopies = book.TotalCopies;

            await _db.SaveChangesAsync();
            return true;
        }
    }
}
