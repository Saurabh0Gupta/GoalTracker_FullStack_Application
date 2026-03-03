using AutoMapper;
using GoalTracker.Core.DTOs.DailyGoalLog;
using GoalTracker.Core.Entities;
using GoalTracker.Core.Interfaces;

namespace GoalTracker.Comman.Mapping
{
    public class DailyGoalLogProfile : Profile
    {
        public DailyGoalLogProfile() {
            CreateMap<CreateDailyGoalLogDto, DailyGoalLog>();

            CreateMap<DailyGoalLog, DailyGoalLogDto>();
        }
    }
}
