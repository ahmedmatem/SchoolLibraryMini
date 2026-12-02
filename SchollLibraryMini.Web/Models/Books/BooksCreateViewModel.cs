using SchollLibraryMini.Web.Validation.BookValidations;
using SchoolLibraryMini.Data.Entities;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchollLibraryMini.Web.Models.Books
{
    public class BooksCreateViewModel
    {
        [Required(ErrorMessage = "{0} е задължително поле")]
        [Display(Name = "Заглавие")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Display(Name = "Автор")]
        public string AuthorName { get; set; } = string.Empty;

        [Required]
        [MaxLength(13, ErrorMessage = "{0} е задължително поле.")]
        public string ISBN { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} е задължително поле")]
        [DisplayName("Година на издаване")]
        //[Range(1900, int.MaxValue, ErrorMessage = "{0} трябва да е ноне {1}г.")]
        [PublicationYear(1900)]
        public int PublicationYear { get; set; }

        [Required(ErrorMessage = "{0} е задължително поле")]
        [DisplayName("Брой копия")]
        [Range(1, 20, ErrorMessage = "Между {1} и {2} трябва да е полето {0}")]
        public int TotalCopies { get; set; }
    }
}
