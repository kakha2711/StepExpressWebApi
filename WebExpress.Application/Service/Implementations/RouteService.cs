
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


        public async Task<ICollection<GetRouteDTO>> GetAllRoutesAsync()
        {
            var routes = await _routeRepository.GetAllRoutesAsync();

            return await Task.FromResult(_mapper.Map<ICollection<GetRouteDTO>>(routes));
        }

        public async Task<GetRouteDTO> GetRouteByIdAsync(int id)
        {
            var route = await _routeRepository.GetRouteByIdAsync(id);
            return await Task.FromResult(_mapper.Map<GetRouteDTO>(route));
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

        public void UpdateRoute(UpdateRouteDTO route)
        {
            if (route == null)
            {
                throw new ArgumentNullException(nameof(route));
            }
            _routeRepository.UpdateRoute(_mapper.Map<Route>(route));
            _unitOfWork.SaveChangesAsync();
        }

        public void DeleteRoute(UpdateRouteDTO route)
        {
            if (route == null)
            {
                throw new ArgumentNullException(nameof(route));
            }
            _routeRepository.DeleteRoute(_mapper.Map<Route>(route));
            _unitOfWork.SaveChangesAsync();
        }
       
    }
}
