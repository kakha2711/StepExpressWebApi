
using WebExpress.Domane.Interface;
using WebExpress.Domane.Models.Entities;
using WebExpress.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace WebExpress.Infrastructure.Repository
{
    public class RouteRepository : IRouteRepository
    {
        private readonly StepExpresDbContext _context;
        
        public RouteRepository(StepExpresDbContext context)
        {
            _context = context;
        }

        public async Task<ICollection<Route>> GetAllRoutesAsync()
        {
            return await _context.Routes
                .Include(r => r.Truck)
                .Include(r => r.Driver)
                .ToListAsync();
        }

        public async Task<Route> GetRouteById(int id)
        {
            return await _context.Routes
                .Include(r => r.Truck)
                .Include(r => r.Driver)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        //public async Task<Route> GetRouteByIdAsync(int id)
        //{
        //    return await _context.Routes.FindAsync(id);
        //}

        public async Task CreateRouteAsync(Route route)
        {
            await _context.Routes.AddAsync(route);
        }

        public void UpdateRoute(Route route)
        {
            _context.Routes.Update(route);
        }

        public void DeleteRoute(Route route)
        {
            _context.Routes.Remove(route);
        }
       
        public void CompleteRoute(Route route)
        {
            _context.Routes.Update(route);
        }
    }
}
