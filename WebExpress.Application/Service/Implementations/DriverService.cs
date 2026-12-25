
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using WebExpress.Application.Service.Interface;
using WebExpress.Domane.Interface;
using WebExpress.Domane.Models.DTOs.DriverDTOs;
using WebExpress.Domane.Models.DTOs.UserDTOs;
using WebExpress.Domane.Models.Entities;

namespace WebExpress.Application.Service.Implementations
{
    public class DriverService : IDriverService
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IDriverRepository _driverRepository;
        private readonly IAuthService _authService;
        private readonly UserManager<ApplicationUser> _userManager;

        public DriverService(IDriverRepository driverRepository, IUnitOfWork unitOfWork, IMapper mapper, IAuthService authService, UserManager<ApplicationUser> userManager)
        {
            _driverRepository = driverRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _authService = authService;
            _userManager = userManager;
        }

        public async Task<ICollection<DriverDTO>> GetAllDriversAsync()
        {
            ICollection<Driver> drivers = await _driverRepository.GetAllDriversAsync();

            ICollection<DriverDTO> driversDTO = _mapper.Map<ICollection<DriverDTO>>(drivers);

            return driversDTO;
        }

        public async Task<DriverDTO> GetDriverByIdAsync(int id)
        {
            var driver = await _driverRepository.GetDriverByIdAsync(id);

            var driverDTO = _mapper.Map<DriverDTO>(driver);

            return driverDTO;
        }
        
        public async Task CreateDriverAsync(CreateDriverDTO createDriverDTO)
        {
            var driver = _mapper.Map<Driver>(createDriverDTO);
            await _driverRepository.CreateDriverAsync(driver);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateDriverAsync(int id, UpdateDriverDTO updateDriverDTO)
        {
            var driver = await _driverRepository.GetDriverByIdAsync(id);

            if(driver == null)
            {
                throw new Exception("Driver not found");
            }

            _mapper.Map(updateDriverDTO, driver);
            _driverRepository.UpdateDriver(driver);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteDriverAsync(int id)
        {
            var driver = await _driverRepository.GetDriverByIdAsync(id);

            if(driver == null)
            {
                throw new Exception("Driver not found");
            }

            _driverRepository.DeleteDriver(driver);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> LinkUserToDriver(int driverId, UserEmaileDTO dto)
        {
            var user = await _authService.GetUserByEmale(dto);

            var result = await _driverRepository.LinkUserToDriver(driverId, user.Id);

            var createRole = await _userManager.AddToRoleAsync(user, "Driver");

            if (result)
            {
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
