using GoalTracker.Core.DTOs.Goal;

namespace GoalTracker.Core.Interfaces
{
    public interface IGoalService
    {
        Task<IEnumerable<GoalWithStreakDto>> GetUserGoalsAsync(Guid userId);
        Task<GoalDto> GetGoalByIdAsync(Guid goalId, Guid userId);
        Task<GoalDto> CreateGoalAsync(CreateGoalDto dto, Guid userId);
        Task<GoalDto> UpdateGoalAsync(Guid goalId, UpdateGoalDto dto, Guid userId);
        Task DeleteGoalAsync(Guid goalId, Guid userId);
        Task<IEnumerable<GoalDto>> GetGoalByUserIdAsync(Guid userId);
        Task<GoalStatsDto> GetGoalStatsAsync(Guid goalId, Guid userId);
        Task<OverallStatsDto> GetOverallStatsAsync(Guid userId);
    }
}
