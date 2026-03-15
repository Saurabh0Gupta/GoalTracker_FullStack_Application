using AutoMapper;
using GoalTracker.Core.DTOs.Auth;
using GoalTracker.Core.Entities;

namespace GoalTracker.Comman.Mapping
{
    public class Authentication : Profile
    {
        public Authentication()
        {
            // Request DTOs to Entities
            CreateMap<RegisterRequestDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.MapFrom(src => src.Password))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Goals, opt => opt.Ignore());

            // Entities to Response DTOs
            CreateMap<User, AuthResponseDto>().
                ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FirstName + " " + src.LastName));

        }
    }
}

