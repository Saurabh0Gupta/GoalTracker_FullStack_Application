using AutoMapper;
using GoalTracker.Core.DTOs.User;
using GoalTracker.Core.Entities;

namespace GoalTracker.Comman.Mapping
{
    public class UserProfile : Profile
    {
        public UserProfile() 
        {
            CreateMap<User, UserDto>().
                ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FirstName + " " + src.LastName));
        }
    }
}
