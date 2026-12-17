
namespace WebExpress.Domane.Models.DTOs.UserDTOs
{
    public class AuthResponseDTO
    {
        public string Token { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string Mesage { get; set; }

        public string RefreshToken { get; set; }
        public DateTime RefreshTokenExperienseToken { get; set; }
    }
}
