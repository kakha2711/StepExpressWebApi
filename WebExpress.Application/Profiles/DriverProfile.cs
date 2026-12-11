using AutoMapper;
using WebExpress.Domane.Models.DTOs.DriverDTOs;
using WebExpress.Domane.Models.Entities;

namespace WebExpress.Application.Profiles
{
    public class DriverProfile : Profile
    {
        public DriverProfile()
        {
            CreateMap<Driver, DriverDTO>().ReverseMap();
            CreateMap<Driver, CreateDriverDTO>().ReverseMap();
            CreateMap<Driver, UpdateDriverDTO>().ReverseMap();
        }
    }
}
