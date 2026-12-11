
using Microsoft.EntityFrameworkCore;
using WebExpress.Domane.Interface;
using WebExpress.Domane.Models.Entities;
using WebExpress.Infrastructure.Data;

namespace WebExpress.Infrastructure.Repository
{
    public class DriverRepository: IDriverRepository
    {
        private readonly StepExpresDbContext _context;

        public DriverRepository(StepExpresDbContext context)
        {
            _context = context;
        }

        public async Task<ICollection<Driver>> GetAllDriversAsync()
        {
            var tt = await _context.Drivers
                //.Include(d => d.routes)
                //.ThenInclude(r => r.Truck)
                .ToListAsync();

            return tt;
        }

        public async Task<Driver> GetDriverByIdAsync(int id)
        {
            return await _context.Drivers.FindAsync(id);
        }

        public async Task CreateDriverAsync(Driver driver)
        {
            _context.Drivers.Add(driver);
        }

        public void UpdateDriver(Driver driver)
        {
            _context.Drivers.Update(driver);
        }

        public void DeleteDriver(Driver driver)
        {
           
            driver.IsActive = false;

            if (driver != null)
            {
                UpdateDriver(driver);
            }
        }
    }
}
