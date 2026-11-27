using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SchoolLibraryMini.Services.DTOs.Books
{
    public class BooksCreateDto
    {
        public string Title { get; set; } = string.Empty;

        public string AuthorName { get; set; } = string.Empty;

        public string ISBN { get; set; } = string.Empty;

        public int PublicationYear { get; set; }

        public int TotalCopies { get; set; }
    }
}
