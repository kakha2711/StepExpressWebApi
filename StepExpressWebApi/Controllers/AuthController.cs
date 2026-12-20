using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebExpress.Application.Service.Interface;
using WebExpress.Domane.Models.DTOs.RoleDTO;
using WebExpress.Domane.Models.DTOs.UserDTOs;

namespace StepExpressWebApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDto)
        {
            var result = await _authService.RegisterUserAsync(registerDto, registerDto.PasswordHash);

            if (result.Succeeded)
            {
                return Ok("User registered successfully.");
            }
            else
            {
                return BadRequest(result.Errors);
            }
        }


        [HttpPost]
        public async Task<IActionResult> CreateSuperAdmin(SuperAdminDTO dto)
        {
            await _authService.CreateSuperAdminAsync(dto);
            return Ok("SuperAdmin created successfully.");
        }

        [HttpPost]
        public async Task<IActionResult> LogIn([FromBody] LogInDTO logInDto)
        {
            var authResponse = await _authService.LogInUser(logInDto);
            if (authResponse.Token == null)
            {
                return Unauthorized(authResponse.Mesage);
            }
            else
            {
                return Ok(authResponse);
            }
        }


        [HttpPost]
        public async Task<IActionResult> RefreshToken( RefreshTokenDTO refreshTokenDto)
        {
            var authResponse = await _authService.RefreshTokenAsync(refreshTokenDto);
            
            if (authResponse.Token == null)
               return Unauthorized(authResponse.Mesage);
            
                return Ok(authResponse);
            
        }
    }
}
