namespace GoalTracker.Core.DTOs.Goal
{
    public class GoalWithStreakDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int CurrentStreak { get; set; }
        public int BestStreak { get; set; }
        public DateTime? LastCompletedDate { get; set; }
        public DateTime CreatedAt { get; set; }

        // Helper properties for UI
        public bool IsCompletedToday => LastCompletedDate?.Date == DateTime.UtcNow.Date;
        public bool NeedsRating => !IsCompletedToday;
        public string StreakDisplay => CurrentStreak > 0 ? $"{CurrentStreak} 🔥" : "0";
    }
}
