
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using WebExpress.Application.Service.Interface;
using WebExpress.Domane.Models.DTOs.UserDTOs;
using WebExpress.Domane.Models.Entities;

namespace WebExpress.Application.Service.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public AuthService(UserManager<ApplicationUser> userManager, IMapper mapper)
        {
            _userManager = userManager;
            _mapper = mapper;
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

        public async Task<bool> LogInUser(LogInDTO user)
        {
            var existingUser = await _userManager.FindByEmailAsync(user.Email);
            if (existingUser == null)
            {
                // User with the provided email does not exist
                return false;
            }
            var passwordValid = await _userManager.CheckPasswordAsync(existingUser, user.PasswordHash);
            return passwordValid;
        }
    }
}
