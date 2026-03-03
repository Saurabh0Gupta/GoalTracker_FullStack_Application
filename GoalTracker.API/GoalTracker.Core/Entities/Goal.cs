using GoalTracker.Core.Entities.Base;

namespace GoalTracker.Core.Entities
{
    public class Goal : BaseEntity
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public Guid UserId { get; set; }
        public User? User { get; set; }

        public int CurrentStreak { get; set; }
        public int BestStreak { get; set; }
        public DateTime? LastCompletedDate { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<DailyGoalLog> DailyLogs { get; set; } = new List<DailyGoalLog>();
    }
}
