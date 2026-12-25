using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebExpress.Application.Service.Interface;
using WebExpress.Domane.Models.DTOs.TrukDTO;

namespace StepExpressWebApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class TruckController : ControllerBase
    {
        private readonly ITruckService _truckService;

        public TruckController(ITruckService truckService)
        {
            _truckService = truckService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTrucks()
        {
            var trucks = await _truckService.GetAllTrucksAsync();
            return Ok(trucks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTruckById(int id)
        {
            var truck = await _truckService.GetTruckByIdAsync(id);
            if (truck == null)
            {
                return NotFound();
            }
            return Ok(truck);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTruck(CreateTruckDTO truck)
        {
            await _truckService.CreateTruckAsync(truck);
            return Created();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTruck(int id, UpdateTruckDTO truck)
        {
            await _truckService.UpdateTruckAsync(id, truck);
           return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTruck(int id)
        {
            await _truckService.DeleteTruckAsync(id);
            return NoContent();
        }
    }
}
