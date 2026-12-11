
using WebExpress.Domane.Models.Entities;

namespace WebExpress.Domane.Interface
{
    public interface ITruckRepository
    {
        Task<ICollection<Truck>> GetAllTrucksAsync();
        Task<Truck> GetTruckByIdAsync(int id);
        Task CreateTruckAsync(Truck truck);
        void UpdateTruck(Truck truck);
        void DeleteTruck(Truck truck);
    }
}
