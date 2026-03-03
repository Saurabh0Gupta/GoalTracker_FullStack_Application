using AutoMapper;
using GoalTracker.Core.DTOs.Goal;
using GoalTracker.Core.Entities;
using GoalTracker.Core.Exceptions;
using GoalTracker.Core.Interfaces;

namespace GoalTracker.Core.Services
{
    public class GoalService : IGoalService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private const int MAX_ACTIVE_GOALS = 7;

        public GoalService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<GoalWithStreakDto>> GetUserGoalsAsync(Guid userId)
        {
            var goals = await _unitOfWork.Goals.GetActiveGoalsByUserIdAsync(userId);

            return goals.Select(g => new GoalWithStreakDto
            {
                Id = g.Id,
                Title = g.Title,
                Description = g.Description,
                CurrentStreak = g.CurrentStreak,
                BestStreak = g.BestStreak,
                LastCompletedDate = g.LastCompletedDate,
                CreatedAt = g.CreatedAt
            });
        }

        public async Task<GoalDto> GetGoalByIdAsync(Guid goalId, Guid userId)
        {
            var goal = await _unitOfWork.Goals.FirstOrDefaultAsync(
                g => g.Id == goalId && g.UserId == userId && g.IsActive);

            if (goal == null)
                throw new NotFoundException("Goal not found");

            return MapToDto(goal);
        }

        public async Task<GoalDto> CreateGoalAsync(CreateGoalDto dto, Guid userId)
        {
            // Check max goals limit
            var activeGoalsCount = await _unitOfWork.Goals.GetActiveGoalCountByUserIdAsync(userId);
            if (activeGoalsCount >= MAX_ACTIVE_GOALS)
                throw new ValidationException($"Maximum {MAX_ACTIVE_GOALS} active goals allowed");

            var goal = new Goal
            {
                Title = dto.Title,
                Description = dto.Description,
                UserId = userId,
                CurrentStreak = 0,
                BestStreak = 0
            };

            await _unitOfWork.Goals.AddAsync(goal);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(goal);
        }

        public async Task<GoalDto> UpdateGoalAsync(Guid goalId, UpdateGoalDto dto, Guid userId)
        {
            var goal = await _unitOfWork.Goals.FirstOrDefaultAsync(
                g => g.Id == goalId && g.UserId == userId && g.IsActive);

            if (goal == null)
                throw new NotFoundException("Goal not found");

            goal.Title = dto.Title;
            goal.Description = dto.Description;

            await _unitOfWork.Goals.UpdateAsync(goal);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(goal);
        }

        public async Task DeleteGoalAsync(Guid goalId, Guid userId)
        {
            var goal = await _unitOfWork.Goals.FirstOrDefaultAsync(
                g => g.Id == goalId && g.UserId == userId);

            if (goal == null)
                throw new NotFoundException("Goal not found");

            // Soft delete
            goal.IsActive = false;
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<GoalDto>> GetGoalByUserIdAsync(Guid userId)
        {
            var allGoals = await _unitOfWork.Goals.GetGoalByUserIdAsync(userId);
            return _mapper.Map<IEnumerable<GoalDto>>(allGoals);
        }

        public async Task<GoalStatsDto> GetGoalStatsAsync(Guid goalId, Guid userId)
        {
            var goal = await _unitOfWork.Goals.GetGoalWithLogsAsync(goalId, userId);

            if (goal == null)
                throw new NotFoundException("Goal not found");

            var logs = goal.DailyLogs.ToList();
            var today = DateTime.UtcNow.Date;

            // Average rating across all logs
            var averageRating = logs.Any()
                ? Math.Round(logs.Average(l => (double)l.Rating), 1)
                : 0;

            // Completion rate over last 30 days
            var thirtyDaysAgo = today.AddDays(-29);
            var logsInLast30 = logs.Count(l => l.Date.Date >= thirtyDaysAgo);
            var completionRate = Math.Round((logsInLast30 / 30.0) * 100, 1);

            // Last 7 days summary (oldest → newest so chart reads left to right)
            var last7Days = Enumerable.Range(0, 7)
                .Select(i => today.AddDays(-6 + i))
                .Select(date =>
                {
                    var log = logs.FirstOrDefault(l => l.Date.Date == date);
                    return new DailyLogSummaryDto
                    {
                        Date = date,
                        Rating = log?.Rating,
                        Notes = log?.Notes
                    };
                })
                .ToList();

            return new GoalStatsDto
            {
                GoalId = goal.Id,
                Title = goal.Title ?? string.Empty,
                CurrentStreak = goal.CurrentStreak,
                BestStreak = goal.BestStreak,
                AverageRating = averageRating,
                TotalDaysLogged = logs.Count,
                DaysSinceCreated = (int)(today - goal.CreatedAt.Date).TotalDays,
                CompletionRate = completionRate,
                Last7Days = last7Days
            };
        }

        public async Task<OverallStatsDto> GetOverallStatsAsync(Guid userId)
        {
            var goals = await _unitOfWork.Goals.GetAllGoalsWithLogsAsync(userId);
            var goalList = goals.ToList();

            var today = DateTime.UtcNow.Date;
            var allLogs = goalList.SelectMany(g => g.DailyLogs).ToList();

            var overallBestStreak = goalList.Any() ? goalList.Max(g => g.BestStreak) : 0;
            var totalUniqueDaysActive = allLogs.Select(l => l.Date.Date).Distinct().Count();
            var overallAverageRating = allLogs.Any()
                ? Math.Round(allLogs.Average(l => (double)l.Rating), 1)
                : 0;
            var todayRatedCount = goalList.Count(g => g.LastCompletedDate.HasValue && g.LastCompletedDate.Value.Date == today);

            // Activity per day for the last 90 days
            var activityByDate = Enumerable.Range(0, 90)
                .Select(i => today.AddDays(-89 + i))
                .Select(date =>
                {
                    var logsOnDate = allLogs.Where(l => l.Date.Date == date).ToList();
                    return new DailyActivityDto
                    {
                        Date = date,
                        GoalsRated = logsOnDate.Count,
                        TotalGoals = goalList.Count,
                        AverageRating = logsOnDate.Any()
                            ? Math.Round(logsOnDate.Average(l => (double)l.Rating), 1)
                            : 0
                    };
                })
                .ToList();

            // Per-goal performance summary
            var goalPerformances = goalList.Select(g =>
            {
                var logs = g.DailyLogs.ToList();
                var thirtyDaysAgo = today.AddDays(-29);
                var logsInLast30 = logs.Count(l => l.Date.Date >= thirtyDaysAgo);

                return new GoalPerformanceDto
                {
                    GoalId = g.Id,
                    Title = g.Title ?? string.Empty,
                    BestStreak = g.BestStreak,
                    CurrentStreak = g.CurrentStreak,
                    AverageRating = logs.Any() ? Math.Round(logs.Average(l => (double)l.Rating), 1) : 0,
                    CompletionRate = Math.Round((logsInLast30 / 30.0) * 100, 1),
                    TotalDaysLogged = logs.Count
                };
            }).ToList();

            return new OverallStatsDto
            {
                TotalGoals = goalList.Count,
                OverallBestStreak = overallBestStreak,
                TotalUniqueDaysActive = totalUniqueDaysActive,
                OverallAverageRating = overallAverageRating,
                TodayRatedCount = todayRatedCount,
                TodayTotalGoals = goalList.Count,
                ActivityByDate = activityByDate,
                GoalPerformances = goalPerformances
            };
        }

        private GoalDto MapToDto(Goal goal)
        {
            return new GoalDto
            {
                Id = goal.Id,
                Title = goal.Title,
                Description = goal.Description,
                CreatedAt = goal.CreatedAt
            };
        }
    }
}

