
using Microsoft.EntityFrameworkCore;
using WebExpress.Domane.Interface;
using WebExpress.Domane.Models.Entities;
using WebExpress.Infrastructure.Data;

namespace WebExpress.Infrastructure.Repository
{
    public class DriverRepository : IDriverRepository
    {
        private readonly StepExpresDbContext _context;

        public DriverRepository(StepExpresDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Gets all drivers table
        /// </summary>
        /// <returns>ICollection<Driver></returns>
        
        public async Task<ICollection<Driver>> GetAllDriversAsync()
        {
            return await _context.Drivers.ToListAsync();
        }

        /// <param name="id">მძღოლის ID</param>
        /// <returns>მოთხოვნილი აიდის შესაბამისად მძღოლი</returns>
        /// <summary>
        /// მხოლოდ ადმინს შეუძლია გამოძახება
        /// </summary>
        public async Task<Driver> GetDriverByIdAsync(int id)
        {
            return await _context.Drivers.FindAsync(id);
        }

        public async Task CreateDriverAsync(Driver driver)
        {
           await _context.Drivers.AddAsync(driver);
        }

        public void UpdateDriver(Driver driver)
        {
            _context.Drivers.Update(driver);
        }

        public void DeleteDriver(Driver driver)
        {
            driver.IsActive = false;
            UpdateDriver(driver);
        }

        public async Task<bool> LinkUserToDriver(int driverId, string userId)
        {
            var driver = await GetDriverByIdAsync(driverId);

            if (driver == null) return false;

            driver.ApplicationUserId = userId;

            var result = _context.Drivers.Update(driver);

            if (result != null)
            {
                return true;
            }

            return false;
        }
    }
}
