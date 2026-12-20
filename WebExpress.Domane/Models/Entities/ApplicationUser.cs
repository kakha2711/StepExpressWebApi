
using Microsoft.AspNetCore.Identity;

namespace WebExpress.Domane.Models.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExperienseToken { get; set; }
    }
}
