
using System.ComponentModel.DataAnnotations;

namespace WebExpress.Domane.Models.DTOs.UserDTOs
{
    public class LogInDTO
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string PasswordHash { get; set; }
    }
}
