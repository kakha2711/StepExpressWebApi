
using AutoMapper;
using WebExpress.Application.Service.Interface;
using WebExpress.Domane.Interface;
using WebExpress.Domane.Models.DTOs.TrukDTO;
using WebExpress.Domane.Models.Entities;

namespace WebExpress.Application.Service.Implementations
{
    public class TruckService : ITruckService
    {
        private readonly ITruckRepository _truckRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public TruckService(ITruckRepository truckRepository, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _truckRepository = truckRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }


        public async Task<ICollection<GetTruckDTO>> GetAllTrucksAsync()
        {
            var trucks = await _truckRepository.GetAllTrucksAsync();
            return trucks.Select(t => _mapper.Map<GetTruckDTO>(t)).ToList();

        }

        public async Task<GetTruckDTO> GetTruckByIdAsync(int id)
        {
            var truck = await _truckRepository.GetTruckByIdAsync(id);
            return _mapper.Map<GetTruckDTO>(truck);
        }

        public async Task CreateTruckAsync(CreateTruckDTO truck)
        {
            var truckEntity = _mapper.Map<Truck>(truck);
            await _truckRepository.CreateTruckAsync(truckEntity);
            await _unitOfWork.SaveChangesAsync();
        }

        public void UpdateTruck(int Id, UpdateTruckDTO truck)
        {
            
            if (truck == null)
            {
                throw new Exception($"Truck with ID {Id} not found.");
            }

           
            truck.Id = Id; 
            var existingTruck = _truckRepository.GetTruckByIdAsync(Id).Result;

            var truckEntity = _mapper.Map(truck, existingTruck);

            //var truckEntity = _mapper.Map<Truck>(truck);
            _truckRepository.UpdateTruck(truckEntity);
            _unitOfWork.SaveChangesAsync();
        }
        public void DeleteTruck(UpdateTruckDTO truck)
        {
            var truckEntity = _mapper.Map<Truck>(truck);
            _truckRepository.DeleteTruck(truckEntity);
            _unitOfWork.SaveChangesAsync();
        }
    }
}
