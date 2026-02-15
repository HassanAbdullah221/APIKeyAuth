using AutoMapper;
using WebApplication4.DTOs;
using WebApplication4.Models;

namespace WebApplication4.Mappings
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
           
            CreateMap<UserDto, User>().ReverseMap();

            
        }
    }
}
