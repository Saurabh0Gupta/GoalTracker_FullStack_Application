namespace GoalTracker.Core.DTOs.Goal
{
    public class OverallStatsDto
    {
        public int TotalGoals { get; set; }
        public int OverallBestStreak { get; set; }
        public int TotalUniqueDaysActive { get; set; }
        public double OverallAverageRating { get; set; }
        public int TodayRatedCount { get; set; }
        public int TodayTotalGoals { get; set; }
        public List<DailyActivityDto> ActivityByDate { get; set; } = new();
        public List<GoalPerformanceDto> GoalPerformances { get; set; } = new();
    }

    public class DailyActivityDto
    {
        public DateTime Date { get; set; }
        public int GoalsRated { get; set; }
        public int TotalGoals { get; set; }
        public double AverageRating { get; set; }
    }

    public class GoalPerformanceDto
    {
        public Guid GoalId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int BestStreak { get; set; }
        public int CurrentStreak { get; set; }
        public double AverageRating { get; set; }
        public double CompletionRate { get; set; }
        public int TotalDaysLogged { get; set; }
    }
}
