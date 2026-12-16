using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebExpress.Application.Service.Interface;
using WebExpress.Domane.Models.DTOs.DriverDTOs;

namespace StepExpressWebApi.Controllers
{
    [Authorize]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DriveController : ControllerBase
    {
        private readonly IDriverService _driverService;

        public DriveController(IDriverService driverService)
        {
            _driverService = driverService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDrivers()
        {
            var drivers = await _driverService.GetAllDriversAsync();
            return Ok(drivers);
        }

        //[AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDriverById(int id)
        {
            var driver = await _driverService.GetDriverByIdAsync(id);
            if (driver == null)
            {
                return NotFound();
            }
            return Ok(driver);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDriver(CreateDriverDTO driverDTO)
        {
           
            await _driverService.CreateDriverAsync(driverDTO);

            return Created();

        }

        [HttpPut("{id}")]//ეს მეთოდი გამოიყენება როუტერის პარამეტრებიდან id-ის მიღებისთვის ეს არის სავალდებულო მეთოდი როუტერის პარამეტრებიდან id-ის მიღებისთვის
        public async Task<IActionResult> UpdateDriverFromRouterParams(int id, [FromBody] UpdateDriverDTO driverDTO)
        {
            _driverService.UpdateDriver(id, driverDTO);
            return NoContent();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateDriverFromQueryParams([FromQuery] int id, [FromBody] UpdateDriverDTO driverDTO)
        {
            _driverService.UpdateDriver(id, driverDTO);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDriver(int id)
        {
            _driverService.DeleteDriver(id);
            return NoContent();
        }
    }
}
