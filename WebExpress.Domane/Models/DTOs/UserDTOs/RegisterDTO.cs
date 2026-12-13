
using System.ComponentModel.DataAnnotations;

namespace WebExpress.Domane.Models.DTOs.UserDTOs
{
    public class RegisterDTO
    {
        public string UserName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        //[DataType(DataType.Password)]
        public string PasswordHash { get; set; }
        [Required]
        [Compare("PasswordHash", ErrorMessage = "Password and Confirm Password do not match.")]
        public string ConfirmPassword { get; set; }
    }
}
