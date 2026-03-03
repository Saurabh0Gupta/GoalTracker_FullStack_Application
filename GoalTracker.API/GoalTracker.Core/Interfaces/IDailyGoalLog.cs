using GoalTracker.Core.DTOs.DailyGoalLog;
using GoalTracker.Core.Entities;

namespace GoalTracker.Core.Interfaces
{
    public interface IDailyGoalLog
    {
        Task<DailyGoalLogDto> CreateAsync(CreateDailyGoalLogDto dailyGoalLog);
        Task<DailyGoalLogDto> UpdateAsync(UpdateDailyGoalLogDto dailyGoalLog);
        //Task Remove(Guid dailyGoalLog);
    }
}
