

using WebExpress.Domane.Models.DTOs.TrukDTO;

namespace WebExpress.Application.Service.Interface
{
    public interface ITruckService
    {
        Task<ICollection<TruckDTO>> GetAllTrucksAsync();
        Task<TruckDTO> GetTruckByIdAsync(int id);
        Task CreateTruckAsync(CreateTruckDTO createTruckDTO);
        Task UpdateTruckAsync(int id, UpdateTruckDTO updateTruckDTO);
        Task DeleteTruckAsync(int id);
    }
}
