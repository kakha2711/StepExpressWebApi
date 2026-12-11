
using WebExpress.Domane.Models.DTOs.Route;

namespace WebExpress.Application.Service.Interface
{
    public interface IRouteService
    {
        Task<ICollection<GetRouteDTO>> GetAllRoutesAsync();
        Task<GetRouteDTO> GetRouteByIdAsync(int id);
        Task CreateRouteAsync(CreateRouteDTO route);
        void UpdateRoute(UpdateRouteDTO route);
        void DeleteRoute(UpdateRouteDTO route);
    }
}
