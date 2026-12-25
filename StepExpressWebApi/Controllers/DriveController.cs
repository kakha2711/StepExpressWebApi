using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebExpress.Application.Service.Interface;
using WebExpress.Domane.Models.DTOs.DriverDTOs;
using WebExpress.Domane.Models.DTOs.UserDTOs;

namespace StepExpressWebApi.Controllers
{
    //[Authorize]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DriveController : ControllerBase
    {
        private readonly IDriverService _driverService;

        public DriveController(IDriverService driverService)
        {
            _driverService = driverService;
        }

        /// <summary>
        /// ყველა მძღოლების მიღება
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllDrivers()
        {
            var drivers = await _driverService.GetAllDriversAsync();
            return Ok(drivers);
        }
        ///<param name="id"> მძღოლის  აიდის მიხედვით</param>
        ///<returns></returns>
        ///<summary>
        ///მოთხოვნილი აიდის შესაბამისად მძღოლი
        /// </summary>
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
           //es ar mushaobs da unda shevamowmo
            await _driverService.CreateDriverAsync(driverDTO);

            return Created();

        }

       
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDriverFromRouterParams(int id, [FromBody] UpdateDriverDTO driverDTO)
        {
            await _driverService.UpdateDriverAsync(id, driverDTO);
            return NoContent();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateDriverFromQueryParams([FromQuery] int id, [FromBody] UpdateDriverDTO driverDTO)
        {
            await _driverService.UpdateDriverAsync(id, driverDTO);
            return NoContent();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateDriver([FromRoute] int id, [FromBody] UpdateDriverDTO driverDTO)
        {
            await _driverService.UpdateDriverAsync(id, driverDTO);
            return NoContent();
        }

        [HttpPost("{id}")]
        public async Task<IActionResult> UpdateDriverFromRouteparams(int id, [FromBody] UpdateDriverDTO driverDTO)
        {
            await _driverService.UpdateDriverAsync(id, driverDTO);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDriver(int id)
        {
            await _driverService.DeleteDriverAsync(id);
            return NoContent();
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPut("{driverId}")]
        public async Task<IActionResult> LinkUserToDriver(int driverId,  UserEmaileDTO dto)
        {
            var result = await _driverService.LinkUserToDriver(driverId, dto);
            if (result)
                return Ok("User linked to driver successfully.");

             return BadRequest("Failed to link user to driver.");
          
        }
    }
}
