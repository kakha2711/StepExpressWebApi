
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


        //public async Task<IdentityResult> RegisterUserAsync(string email, string password)
        public async Task<IdentityResult> RegisterUserAsync(RegisterDTO user, string password)
        {
            //var user = new ApplicationUser { UserName = email, Email = email };

            var existingUser = await _userManager.FindByEmailAsync(user.Email);

            if (existingUser != null)
            {
                // User with the same email already exists
                return IdentityResult.Failed(new IdentityError { Description = "User with this email already exists." });
            }

            var newUser = _mapper.Map<ApplicationUser>(user);


            var result = await _userManager.CreateAsync(newUser, password);
            return result;
        }

        public async Task<ApplicationUser> GetUserByEmale(UserEmaleDTO dto)
        {
            return await _userManager.FindByEmailAsync(dto.Email);
            
        }

        public async Task<AuthResponseDTO> LogInUser(LogInDTO user)
        {
            //var existingUser = await _userManager.FindByEmailAsync(user.Email);

            var existingUser = await _userManager.FindByNameAsync(user.Email);

            AuthResponseDTO authResponse = new AuthResponseDTO();

            if (existingUser == null)
            {
                // User with the provided email does not exist
                authResponse.Mesage = "User with the provided email does not exist.";
                return authResponse;
            }

            //var passwordValid = await _userManager.CheckPasswordAsync(existingUser, user.Password);
            var isPasswordValid = await _userManager.CheckPasswordAsync(existingUser, user.PasswordHash);

            if (!isPasswordValid)
            {
                // Invalid password
                authResponse.Mesage = "Invalid password.";
                return authResponse;
            }

            var response = GenerateJwtToken(existingUser);
            await _userManager.UpdateAsync(existingUser);

            return response;
        }

        private AuthResponseDTO GenerateJwtToken(ApplicationUser user)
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
            user.RefreshTokenExperienseToken = DateTime.UtcNow.AddDays(7); // Set refresh token expiration (e.g., 7 days)


            return new AuthResponseDTO
            {
                Token = tokenString,
                ExpiresAt = expiresAt,
                RefreshToken = refreshToken,
                RefreshTokenExperienseToken = user.RefreshTokenExperienseToken ?? DateTime.UtcNow.AddDays(7) // Set refresh token expiration (e.g., 7 days)
            };
        }

        public async Task<AuthResponseDTO> RefreshTokenAsync(RefreshTokenDTO refreshToken)
        {
            AuthResponseDTO authResponseDTO = new AuthResponseDTO();

            if (string.IsNullOrEmpty(refreshToken.RefreshToken))
            {
                authResponseDTO.Mesage = "Refresh token is required.";
                return authResponseDTO;
            }

            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.RefreshToken == refreshToken.RefreshToken);

            if (user == null)
            {
                authResponseDTO.Mesage = "Invalid refresh token.";
                return authResponseDTO;
            }

            if (user.RefreshTokenExperienseToken < DateTime.UtcNow)
            {
                authResponseDTO.Mesage = "Refresh token has expired.";
                return authResponseDTO;
            }

            if (user.RefreshTokenExperienseToken < DateTime.UtcNow + TimeSpan.FromMinutes(60))
            {
                user.RefreshTokenExperienseToken = DateTime.UtcNow.AddDays(7); // Extend refresh token expiration (e.g., 7 days)
                await _userManager.UpdateAsync(user);
            }


            var response = GenerateJwtToken(user);
            await _userManager.UpdateAsync(user);

            return response;
        }


        public async Task CreateSuperAdminAsync(SuperAdminDTO superAdminDTO)
        {
            if (superAdminDTO == null)
                throw new ArgumentNullException(nameof(superAdminDTO));

            var secretKey = _configuration["SuperAdmin:SecretKey"];

            if (string.IsNullOrEmpty(secretKey))
                throw new UnauthorizedAccessException("Invalid secret key.");

            if (superAdminDTO.Secret != secretKey)
                throw new UnauthorizedAccessException("Invalid secret key.");

            var superAdmins = await _userManager.GetUsersInRoleAsync("SuperAdmin");

            if (superAdmins.Any())
                throw new InvalidOperationException("SuperAdmin already exists.");


            var existingUser = await _userManager.FindByEmailAsync(superAdminDTO.Email);

            if (existingUser != null)
            {
                
                throw new Exception("User with this email already exists.");
            }



            var user = new ApplicationUser
            {
                UserName = superAdminDTO.Email,
                Email = superAdminDTO.Email
            };

            var createUser = await _userManager.CreateAsync(user, superAdminDTO.Password);

            if (!createUser.Succeeded)
                throw new Exception("Failed to create super admin user.");

            var createRole = await _userManager.AddToRoleAsync(user, "SuperAdmin");

            if (!createRole.Succeeded)
                throw new Exception("Failed to assign SuperAdmin role to the user.");

        }


    }
}
