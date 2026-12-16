
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebExpress.Application.Service.Interface;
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

            if(existingUser != null)
            {
                // User with the same email already exists
                return IdentityResult.Failed(new IdentityError { Description = "User with this email already exists." });
            }

            var newUser = _mapper.Map<ApplicationUser>(user);


            var result = await _userManager.CreateAsync(newUser, password);
            return result;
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

            if(!isPasswordValid)
            {
                // Invalid password
                authResponse.Mesage = "Invalid password.";
                return authResponse;
            }

            

            return GenerateJwtToken(existingUser);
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

            return new AuthResponseDTO
            {
                Token = tokenString,
                ExpiresAt = expiresAt
            };
        }

    }
}
