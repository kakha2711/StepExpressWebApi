
using AutoMapper;
using WebExpress.Domane.Models.DTOs.Route;
using WebExpress.Domane.Models.Entities;

namespace WebExpress.Application.Profiles
{
    public class RouteProfile : Profile
    {
        public RouteProfile()
        {
            CreateMap<CreateRouteDTO, Route>().ReverseMap();
            CreateMap<UpdateRouteDTO, Route>().ReverseMap();
            CreateMap<Route, GetRouteDTO>().ReverseMap();
        }
    }
}
