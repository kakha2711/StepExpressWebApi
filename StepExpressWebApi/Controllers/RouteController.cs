using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebExpress.Application.Service.Interface;
using WebExpress.Domane.Models.DTOs.Route;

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
        public async Task<IActionResult> UpdateRouteFromRouterParams(int id, [FromBody] UpdateRouteDTO routeDTO)
        {
            _routeService.UpdateRoute( routeDTO);
            return NoContent();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateRouteFromQueryParams([FromQuery] int id, [FromBody] UpdateRouteDTO routeDTO)
        {
            _routeService.UpdateRoute(routeDTO);
            return NoContent();
        }

        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeleteRoute(int id)
        //{
        //    var route = await _routeService.GetRouteByIdAsync(id);

        //    _routeService.DeleteRoute(route);
        //    return NoContent();
        //}
    }
}
