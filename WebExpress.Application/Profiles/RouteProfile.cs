
using AutoMapper;
using WebExpress.Domane.Models.DTOs.Route;
using WebExpress.Domane.Models.Entities;

namespace WebExpress.Application.Profiles
{
    public class RouteProfile : Profile
    {
        public RouteProfile()
        {
            CreateMap< Route, CreateRouteDTO>().ReverseMap();
            CreateMap<Route, UpdateRouteDTO>().ReverseMap();
            CreateMap<Route, GetRouteDTO>().ReverseMap();
        }
    }
}
