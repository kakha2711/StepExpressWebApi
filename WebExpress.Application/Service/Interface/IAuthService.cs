

using Microsoft.AspNetCore.Identity;
using WebExpress.Domane.Models.DTOs.RoleDTO;
using WebExpress.Domane.Models.DTOs.UserDTOs;
using WebExpress.Domane.Models.Entities;

namespace WebExpress.Application.Service.Interface
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterUserAsync(RegisterDTO user, string password);
        Task<AuthResponseDTO> LogInUser(LogInDTO user);
        Task<AuthResponseDTO> RefreshTokenAsync(RefreshTokenDTO refreshToken);
        Task CreateSuperAdminAsync(SuperAdminDTO superAdminDTO);
        Task<ApplicationUser> GetUserByEmale(UserEmaleDTO email);
    }
}
