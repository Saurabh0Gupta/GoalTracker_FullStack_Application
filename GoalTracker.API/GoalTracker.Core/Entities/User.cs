using GoalTracker.Core.Entities.Base;

namespace GoalTracker.Core.Entities
{
    public class User : BaseEntity
    {
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public bool IsOnboardingCompleted { get; set; }
        public ICollection<Goal> Goals { get; set; } = new List<Goal>();
    }
}
