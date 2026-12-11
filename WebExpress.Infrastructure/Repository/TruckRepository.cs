
using WebExpress.Domane.Interface;
using WebExpress.Domane.Models.Entities;
using WebExpress.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace WebExpress.Infrastructure.Repository
{
    public class TruckRepository : ITruckRepository
    {
        private readonly StepExpresDbContext _context;

        public TruckRepository(StepExpresDbContext context)
        {
            _context = context;
        }

        public async Task<ICollection<Truck>> GetAllTrucksAsync()
        {
            return await _context.Trucks.ToListAsync();
        }

        public async Task<Truck> GetTruckByIdAsync(int id)
        {
            return await _context.Trucks.FindAsync(id);
        }

        public async Task CreateTruckAsync(Truck truck)
        {
            await _context.Trucks.AddAsync(truck);
            //await _context.SaveChangesAsync();
        }

        public void UpdateTruck(Truck truck)
        {
            _context.Trucks.Update(truck);
        }

        public void DeleteTruck(Truck truck)
        {
            truck.IsActive = false;
            UpdateTruck(truck);
        }

    }
}
