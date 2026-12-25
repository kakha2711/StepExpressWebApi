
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


        public async Task<ICollection<TruckDTO>> GetAllTrucksAsync()
        {
            var trucks = await _truckRepository.GetAllTrucksAsync();
            //return trucks.Select(t => _mapper.Map<TruckDTO>(t)).ToList();
            return _mapper.Map<ICollection<TruckDTO>>(trucks);
        }

        public async Task<TruckDTO> GetTruckByIdAsync(int id)
        {
            if(id <= 0)
            {
                throw new ArgumentException("Invalid truck ID.");
            }

            var truck = await _truckRepository.GetTruckByIdAsync(id);

            if(truck == null)
            {
                throw new Exception($"Truck with ID {id} not found.");
            }

            return _mapper.Map<TruckDTO>(truck);
        }

        public async Task CreateTruckAsync(CreateTruckDTO createTruckDTO)
        {
            if(createTruckDTO == null)
            {
                throw new ArgumentNullException(nameof(createTruckDTO), "CreateTruckDTO cannot be null.");
            }

            var truck = _mapper.Map<Truck>(createTruckDTO);
            await _truckRepository.CreateTruckAsync(truck);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateTruckAsync(int Id, UpdateTruckDTO updateTruckDTO)
        {   
            if (updateTruckDTO == null)
            {
                throw new ArgumentNullException(nameof(updateTruckDTO), "UpdateTruckDTO cannot be null.");
            }

            var existingTruck = await _truckRepository.GetTruckByIdAsync(Id);

            var truck = _mapper.Map(updateTruckDTO, existingTruck);

            _truckRepository.UpdateTruck(truck);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteTruckAsync(int id)
        {
            var truck = await _truckRepository.GetTruckByIdAsync(id);
            if (truck == null)
            {
                throw new Exception($"Truck with ID {id} not found.");
            }
            _truckRepository.DeleteTruck(truck);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
