
using AutoMapper;
using WebExpress.Domane.Models.DTOs.TrukDTO;
using WebExpress.Domane.Models.Entities;

namespace WebExpress.Application.Profiles
{
    public class TruckProfile : Profile
    {
        public TruckProfile()
        {
            CreateMap<Truck, GetTruckDTO>().ReverseMap();
            CreateMap<Truck, CreateTruckDTO>().ReverseMap();
            CreateMap<Truck, UpdateTruckDTO>().ReverseMap();
        }
    }
}
