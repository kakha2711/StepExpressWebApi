
using WebExpress.Domane.Models.Entities;

namespace WebExpress.Domane.Interface
{
    public interface IDriverRepository
    {
        Task<ICollection<Driver>> GetAllDriversAsync();
        Task<Driver> GetDriverByIdAsync(int id);
        Task CreateDriverAsync(Driver driver);
        void UpdateDriver(Driver driver);
        void DeleteDriver(Driver driver);
        Task<bool> LinkUserToDriver(int driverId, string userId);
    }
}
