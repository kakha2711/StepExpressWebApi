
using WebExpress.Domane.Models.DTOs.Route;

namespace WebExpress.Application.Service.Interface
{
    public interface IRouteService
    {
        Task<ICollection<RouteDTO>> GetAllRoutesAsync();

        Task<RouteDTO> GetRouteByIdAsync(int id);

        Task CreateRouteAsync(CreateRouteDTO createRouteDTO);

        Task UpdateRouteAsync(int id, UpdateRouteDTO updateRouteDTO);

        Task DeleteRouteAsync(int id);

        Task CompleteRouteAsync(int id);
        Task CompleteRouteByDriverAsync(int id, string userId);
    }
}
