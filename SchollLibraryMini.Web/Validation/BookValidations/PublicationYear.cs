using System.ComponentModel.DataAnnotations;

namespace SchollLibraryMini.Web.Validation.BookValidations
{
    public class PublicationYear : ValidationAttribute
    {
        private readonly int _minYear;

        public PublicationYear(int minYear)
        {
            _minYear = minYear;
        }

        protected override ValidationResult? IsValid(
            object? value, 
            ValidationContext validationContext)
        {
            if(value is null)
            {
                return new ValidationResult(
                    $"Полето {validationContext.DisplayName} е задължително.");
            }

            var currentYear = DateTime.Now.Year;
            if(value is int year && year > _minYear && year <= currentYear)
            {
                return ValidationResult.Success;

            }

            return new ValidationResult(
                    $"Полето {validationContext.DisplayName} трябва да е между {_minYear} и {currentYear}.");

        }
    }
}
