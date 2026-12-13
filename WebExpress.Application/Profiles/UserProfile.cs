using AutoMapper;
using WebExpress.Domane.Models.DTOs.UserDTOs;
using WebExpress.Domane.Models.Entities;

namespace WebExpress.Application.Profiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<RegisterDTO, ApplicationUser>().ReverseMap();
            CreateMap<LogInDTO, ApplicationUser>().ReverseMap();
        }
    }
}
