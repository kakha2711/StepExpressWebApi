
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebExpress.Application.Service.Interface;
using WebExpress.Domane.Models.DTOs.RoleDTO;
using WebExpress.Domane.Models.DTOs.UserDTOs;
using WebExpress.Domane.Models.Entities;

namespace WebExpress.Application.Service.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;


        public AuthService(UserManager<ApplicationUser> userManager, IMapper mapper, IConfiguration configuration)
        {
            _userManager = userManager;
            _mapper = mapper;
            _configuration = configuration;
        }


        public async Task<IdentityResult> RegisterUserAsync(RegisterDTO user, string password)
        {

            var existingUser = await _userManager.FindByEmailAsync(user.Email);

            if (existingUser != null)
            {
                // User with the same email already exists
                return IdentityResult.Failed(new IdentityError { Description = "User with this email already exists." });
            }

            //var newUser = _mapper.Map<ApplicationUser>(user);

            var newUser = _mapper.Map(user, new ApplicationUser());
            newUser.UserName = user.Email; // Set the UserName property to the email

            var result = await _userManager.CreateAsync(newUser, password);
            return result;
        }

        public async Task<ApplicationUser> GetUserByEmale(UserEmaileDTO dto)
        {
            return await _userManager.FindByEmailAsync(dto.Email);
            
        }

        public async Task<AuthResponseDTO> LogInUser(LogInDTO loginDto)
        {
            var existingUserFromEmail = await _userManager.FindByEmailAsync(loginDto.Email);

            var existingUserFromUserName = await _userManager.FindByNameAsync(loginDto.UserName);

            AuthResponseDTO authResponse = new AuthResponseDTO();

            if (existingUserFromUserName == null)
            {
                // User with the provided email does not exist
                authResponse.Message = "User with the provided email does not exist.";
                return authResponse;
            }

            //var passwordValid = await _userManager.CheckPasswordAsync(existingUser, user.Password);
            var isPasswordValid = await _userManager.CheckPasswordAsync(existingUserFromUserName, loginDto.PasswordHash);

            if (!isPasswordValid)
            {
                // Invalid password
                authResponse.Message = "Invalid password.";
                return authResponse;
            }

            var response = await GenerateJwtToken(existingUserFromUserName);
            await _userManager.UpdateAsync(existingUserFromUserName);

            return response;
        }

        public async Task<AuthResponseDTO> RefreshTokenAsync(RefreshTokenDTO refreshTokenDTO)
        {
            AuthResponseDTO authResponse = new AuthResponseDTO();

            if (string.IsNullOrEmpty(refreshTokenDTO.RefreshToken))
            {
                authResponse.Message = "Refresh token is required.";
                return authResponse;
            }

            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.RefreshToken == refreshTokenDTO.RefreshToken);

            if (user == null)
            {
                authResponse.Message = "Invalid refresh token.";
                return authResponse;
            }

            if (user.RefreshTokenExpireTime < DateTime.UtcNow)
            {
                authResponse.Message = "Refresh token has expired.";
                return authResponse;
            }

            if (user.RefreshTokenExpireTime < DateTime.UtcNow + TimeSpan.FromMinutes(60))
            {
                user.RefreshTokenExpireTime = DateTime.UtcNow.AddDays(7); // Extend refresh token expiration (e.g., 7 days)
                await _userManager.UpdateAsync(user);
            }


            var response = await GenerateJwtToken(user);
            await _userManager.UpdateAsync(user);

            return response;
        }

        private async Task<AuthResponseDTO> GenerateJwtToken(ApplicationUser user)
        {
            var jwtKey = _configuration["Jwt:Key"];
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];
            var expireMinutes = int.Parse(_configuration["Jwt:ExpirationInMinutes"]);
            var expiresAt = DateTime.UtcNow.AddMinutes(expireMinutes);

            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.UserName)
        };

            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer,
                audience,
                claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);


            var refreshToken = Guid.NewGuid().ToString();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpireTime = DateTime.UtcNow.AddDays(7); // Set refresh token expiration (e.g., 7 days)


            return new AuthResponseDTO
            {
                Token = tokenString,
                ExpiresAt = expiresAt,
                RefreshToken = refreshToken,
                RefreshTokenExpireTime = user.RefreshTokenExpireTime ?? DateTime.UtcNow.AddDays(7) // Set refresh token expiration (e.g., 7 days)
            };
        }

        public async Task CreateSuperAdminAsync(SuperAdminDTO dto)
        {
            
            var secretKey = _configuration["SuperAdmin:SecretKey"];

            if (string.IsNullOrEmpty(secretKey))
                throw new Exception("Invalid secret key.");
            
            if (dto.Secret != secretKey)
                throw new Exception("Invalid secret key.");
            
            var superAdmins = await _userManager.GetUsersInRoleAsync("SuperAdmin");

            if (superAdmins.Any())
                throw new Exception("SuperAdmin already exists.");


            var existingUserFromEmale = await _userManager.FindByEmailAsync(dto.Email);
            var existingUserFromUserName = await _userManager.FindByNameAsync(dto.Email);

            if (existingUserFromEmale != null)
                throw new Exception("User with this email already exists.");

            if (existingUserFromUserName != null)
                throw new Exception("User with this username already exists.");


            var user = new ApplicationUser
            {
                UserName = dto.UserName,
                Email = dto.Email
            };

            var createUser = await _userManager.CreateAsync(user, dto.Password);

            if (!createUser.Succeeded)
                throw new Exception("Failed to create super admin user.");

            var createRole = await _userManager.AddToRoleAsync(user, "SuperAdmin");

            if (!createRole.Succeeded)
            {
                await _userManager.DeleteAsync(user); // Rollback user creation if role assignment fails
                throw new Exception("Failed to assign SuperAdmin role to the user.");
            }

        }

    }
}
