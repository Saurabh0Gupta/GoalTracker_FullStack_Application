using AutoMapper;
using GoalTracker.Core.DTOs.Goal;
using GoalTracker.Core.Entities;

namespace GoalTracker.Comman.Mapping
{
    public class GoalProfile : Profile
    {
        public GoalProfile()
        {
            CreateMap<Goal, GoalDto>();
        }
    }
}
