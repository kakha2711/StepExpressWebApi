using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebExpress.Application.Service.Interface;
using WebExpress.Domane.Models.DTOs.Route;
using WebExpress.Domane.Models.Entities;

namespace StepExpressWebApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class RouteController : ControllerBase
    {
        private readonly IRouteService _routeService;


        public RouteController(IRouteService routeService)
        {
            _routeService = routeService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAllRoutes()
        {
            var routes = await _routeService.GetAllRoutesAsync();
            return Ok(routes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRouteById(int id)
        {
            var route = await _routeService.GetRouteByIdAsync(id);
            if (route == null)
            {
                return NotFound();
            }
            return Ok(route);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoute(CreateRouteDTO routeDTO)
        {
            await _routeService.CreateRouteAsync(routeDTO);
            return Created();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoute(int id, UpdateRouteDTO routeDTO)
        {
            await _routeService.UpdateRouteAsync(id, routeDTO);
            return NoContent();
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> CompleteRouteByAdmin(int id)
        {
            await _routeService.CompleteRouteAsync(id);
            return NoContent();
        }


        [Authorize(Roles = "Driver")]
        [HttpPut("{id}")]
        public async Task<IActionResult> CompleteRouteByDriver(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;


            await _routeService.CompleteRouteByDriverAsync(id, userId);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoute( int id)
        {
            await _routeService.DeleteRouteAsync(id);
            return NoContent();
        }

    }
}
