using Microsoft.AspNetCore.Identity;

namespace SchoolLibraryMini.Data.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
