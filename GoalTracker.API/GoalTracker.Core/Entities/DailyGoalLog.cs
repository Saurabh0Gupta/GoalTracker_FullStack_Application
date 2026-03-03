using GoalTracker.Core.Entities.Base;

namespace GoalTracker.Core.Entities
{
    public class DailyGoalLog : BaseEntity
    {
        public Guid GoalId { get; set; }
        public Goal Goal { get; set; }
        public DateTime Date { get; set; }
        public string Notes { get; set; }
        public int Rating { get; set; } 
    }
}
