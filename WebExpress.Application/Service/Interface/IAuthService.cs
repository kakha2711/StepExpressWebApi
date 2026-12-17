

using Microsoft.AspNetCore.Identity;
using WebExpress.Domane.Models.DTOs.UserDTOs;

namespace WebExpress.Application.Service.Interface
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterUserAsync(RegisterDTO user, string password);
        Task<AuthResponseDTO> LogInUser(LogInDTO user);
        Task<AuthResponseDTO> RefreshTokenAsync(RefreshTokenDTO refreshToken);
    }
}
