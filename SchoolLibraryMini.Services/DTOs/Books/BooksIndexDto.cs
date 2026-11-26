namespace SchoolLibraryMini.Services.DTOs.Books
{
    public class BooksIndexDto
    {
        public Guid BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int PublicationYear { get; set; }
    }
}
