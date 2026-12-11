

using WebExpress.Domane.Models.DTOs.TrukDTO;

namespace WebExpress.Application.Service.Interface
{
    public interface ITruckService
    {
        Task<ICollection<GetTruckDTO>> GetAllTrucksAsync();
        Task<GetTruckDTO> GetTruckByIdAsync(int id);
        Task CreateTruckAsync(CreateTruckDTO truck);
        void UpdateTruck(int id, UpdateTruckDTO truck);
        void DeleteTruck(UpdateTruckDTO truck);
    }
}
