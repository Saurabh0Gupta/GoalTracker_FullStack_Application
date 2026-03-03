namespace GoalTracker.Core.DTOs.Goal
{
    public class GoalStatsDto
    {
        public Guid GoalId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int CurrentStreak { get; set; }
        public int BestStreak { get; set; }
        public double AverageRating { get; set; }
        public int TotalDaysLogged { get; set; }
        public int DaysSinceCreated { get; set; }
        public double CompletionRate { get; set; }
        public List<DailyLogSummaryDto> Last7Days { get; set; } = new();
    }

    public class DailyLogSummaryDto
    {
        public DateTime Date { get; set; }
        public int? Rating { get; set; }
        public string? Notes { get; set; }
    }
}
