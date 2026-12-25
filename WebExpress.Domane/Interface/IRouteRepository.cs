
using WebExpress.Domane.Models.Entities;

namespace WebExpress.Domane.Interface
{
    public interface IRouteRepository
    {
        Task<ICollection<Route>> GetAllRoutesAsync();

        Task<Route> GetRouteById(int id);

        //Task<Route> GetRouteByIdAsync(int id);

        Task CreateRouteAsync(Route route);

        void UpdateRoute(Route route);

        void DeleteRoute(Route route);

        void CompleteRoute(Route route);
    }
}
