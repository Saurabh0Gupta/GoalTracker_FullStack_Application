namespace GoalTracker.Core.DTOs.Goal
{
    public class GoalDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public int BestStreak { get; set; }
        public int CurrentStreak { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
