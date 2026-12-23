
using WebExpress.Domane.Models.DTOs.DriverDTOs;
using WebExpress.Domane.Models.DTOs.UserDTOs;

namespace WebExpress.Application.Service.Interface
{
    public interface IDriverService
    {
        Task<ICollection<DriverDTO>> GetAllDriversAsync();
        Task<DriverDTO> GetDriverByIdAsync(int id);
        Task CreateDriverAsync(CreateDriverDTO driver);
        void UpdateDriver(int id, UpdateDriverDTO driver);
        void DeleteDriver(int id);
        Task<bool> LinkUserToDriver(int driverId, UserEmaleDTO dto);
    }
}
