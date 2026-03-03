namespace GoalTracker.Core.DTOs.DailyGoalLog
{
    public class DailyGoalLogDto
    {
        public Guid Id { get; set; }
        public DateTime Date { get; set; }
        public string? Notes { get; set; }
        public int Rating { get; set; }
    }
}
