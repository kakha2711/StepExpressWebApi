
using AutoMapper;
using WebExpress.Application.Service.Interface;
using WebExpress.Domane.Interface;
using WebExpress.Domane.Models.DTOs.Route;
using WebExpress.Domane.Models.Entities;

namespace WebExpress.Application.Service.Implementations
{
    public class RouteService : IRouteService
    {
        private readonly IRouteRepository _routeRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public RouteService(IRouteRepository routeRepository, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _routeRepository = routeRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }


        public async Task<ICollection<RouteDTO>> GetAllRoutesAsync()
        {
            var routes = await _routeRepository.GetAllRoutesAsync();

            return await Task.FromResult(_mapper.Map<ICollection<RouteDTO>>(routes));
        }

        public async Task<RouteDTO> GetRouteByIdAsync(int id)
        {
            if(id <= 0)
            {
                throw new ArgumentException("Invalid route ID.", nameof(id));
            }

            var route = await _routeRepository.GetRouteById(id);

            if(route == null)
            {
                throw new KeyNotFoundException($"Route with ID {id} not found.");
            }

            return _mapper.Map<RouteDTO>(route);
        }

        public async Task CreateRouteAsync(CreateRouteDTO route)
        {
            if(route == null)
            {
                throw new ArgumentNullException(nameof(route));
            }

            await _routeRepository.CreateRouteAsync(_mapper.Map<Route>(route));
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateRouteAsync(int id, UpdateRouteDTO updateRouteDTO)
        {
            if (updateRouteDTO == null)
            {
                throw new ArgumentNullException(nameof(updateRouteDTO));
            }
            var existingRoute = await _routeRepository.GetRouteById(id);
            if (existingRoute == null)
            {
                throw new KeyNotFoundException($"Route with ID {id} not found.");
            }
            _mapper.Map(updateRouteDTO, existingRoute);
            _routeRepository.UpdateRoute(existingRoute);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteRouteAsync(int id)
        {
            var existingRoute = await _routeRepository.GetRouteById(id);
            if (existingRoute == null)
            {
                throw new KeyNotFoundException($"Route with ID {id} not found.");
            }
            _routeRepository.DeleteRoute(existingRoute);
            await _unitOfWork.SaveChangesAsync();
        }

        //public void DeleteRouteAsync(UpdateRouteDTO route)
        //{
        //    if (route == null)
        //    {
        //        throw new ArgumentNullException(nameof(route));
        //    }
        //    _routeRepository.DeleteRoute(_mapper.Map<Route>(route));
        //    _unitOfWork.SaveChangesAsync();
        //}

        public async Task CompleteRouteAsync(int id)
        {
            var existingRoute = await _routeRepository.GetRouteById(id);
            if (existingRoute == null)
            {
                throw new KeyNotFoundException($"Route with ID {id} not found.");
            }
            existingRoute.Completed = true;
            _routeRepository.CompleteRoute(existingRoute);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task CompleteRouteByDriverAsync(int id)
        {
            var existingRoute = await _routeRepository.GetRouteById(id);
            if (existingRoute == null)
            {
                throw new KeyNotFoundException($"Route with ID {id} not found.");
            }
            existingRoute.Completed = true;
            _routeRepository.CompleteRoute(existingRoute);
            await _unitOfWork.SaveChangesAsync();
        }

    }
}
