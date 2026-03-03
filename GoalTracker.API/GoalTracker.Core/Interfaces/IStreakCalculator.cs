using GoalTracker.Core.Entities;

namespace GoalTracker.Core.Interfaces
{
    public interface IStreakCalculator
    {
        Task<(int CurrentStreak, int BestStreak)> CalculateStreakForGoalAsync(Guid goalId);
        Task UpdateStreakAfterRatingAsync(Goal goal, DateTime ratingDate);
        Task RecalculateAllStreaksForUserAsync(Guid userId);
        bool IsConsecutiveDay(DateTime lastDate, DateTime currentDate);
    }
}
