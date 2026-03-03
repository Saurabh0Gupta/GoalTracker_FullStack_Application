using GoalTracker.Core.Entities;
using GoalTracker.Core.Interfaces;

namespace GoalTracker.Core.Services
{
    public class StreakCalculatorService : IStreakCalculator
    {
        private readonly IUnitOfWork _unitOfWork;

        public StreakCalculatorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public bool IsConsecutiveDay(DateTime lastDate, DateTime currentDate)
        {
            return (currentDate.Date - lastDate.Date).Days == 1;
        }

        public async Task UpdateStreakAfterRatingAsync(Goal goal, DateTime ratingDate)
        {
            var ratingDay = ratingDate.Date;

            if (goal.LastCompletedDate.HasValue)
            {
                var lastDay = goal.LastCompletedDate.Value.Date;

                if (lastDay == ratingDay)
                    return; // Already rated today, no change needed

                if (IsConsecutiveDay(lastDay, ratingDay))
                    goal.CurrentStreak++;
                else
                    goal.CurrentStreak = 1; // Streak broken, reset to 1
            }
            else
            {
                goal.CurrentStreak = 1; // First rating ever
            }

            if (goal.CurrentStreak > goal.BestStreak)
                goal.BestStreak = goal.CurrentStreak;

            goal.LastCompletedDate = ratingDay;

            await _unitOfWork.Goals.UpdateAsync(goal);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<(int CurrentStreak, int BestStreak)> CalculateStreakForGoalAsync(Guid goalId)
        {
            var logs = await _unitOfWork.DailyGoalLogs.FindAsync(l => l.GoalId == goalId);
            var sortedDates = logs.Select(l => l.Date.Date).Distinct().OrderBy(d => d).ToList();

            if (!sortedDates.Any())
                return (0, 0);

            // Calculate best streak across all history
            int bestStreak = 1, streak = 1;
            for (int i = 1; i < sortedDates.Count; i++)
            {
                if (IsConsecutiveDay(sortedDates[i - 1], sortedDates[i]))
                {
                    streak++;
                    if (streak > bestStreak) bestStreak = streak;
                }
                else
                {
                    streak = 1;
                }
            }

            // Calculate current streak: consecutive days ending today or yesterday
            var today = DateTime.UtcNow.Date;
            int currentStreak = 0;
            for (int i = sortedDates.Count - 1; i >= 0; i--)
            {
                var expected = today.AddDays(-currentStreak);
                if (sortedDates[i] == expected)
                    currentStreak++;
                else
                    break;
            }

            return (currentStreak, bestStreak);
        }

        public async Task RecalculateAllStreaksForUserAsync(Guid userId)
        {
            var goals = await _unitOfWork.Goals.GetActiveGoalsByUserIdAsync(userId);
            foreach (var goal in goals)
            {
                var (current, best) = await CalculateStreakForGoalAsync(goal.Id);
                goal.CurrentStreak = current;
                goal.BestStreak = best;

                var logs = await _unitOfWork.DailyGoalLogs.FindAsync(l => l.GoalId == goal.Id);
                goal.LastCompletedDate = logs.Any()
                    ? logs.Max(l => l.Date.Date)
                    : null;

                await _unitOfWork.Goals.UpdateAsync(goal);
            }
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
