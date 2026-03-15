using GoalTracker.Core.DTOs.Goal;
using GoalTracker.Core.Entities;

namespace GoalTracker.Core.Interfaces
{
    public interface IGoalRepository : IRepository<Goal>
    {
        Task<IEnumerable<Goal>> GetActiveGoalsByUserIdAsync(Guid userId);
        Task<Goal?> GetGoalWithLogsAsync(Guid goalId, Guid userId);
        Task<int> GetActiveGoalCountByUserIdAsync(Guid userId);
        Task<IEnumerable<Goal>> GetGoalByUserIdAsync(Guid userId);
        Task<IEnumerable<Goal>> GetAllGoalsWithLogsAsync(Guid userId);
    }
}
