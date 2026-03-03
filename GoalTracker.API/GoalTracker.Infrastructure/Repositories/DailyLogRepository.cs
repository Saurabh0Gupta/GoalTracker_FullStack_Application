using GoalTracker.Core.Entities;
using GoalTracker.Core.Interfaces;
using GoalTracker.Infrastructure.Data;

namespace GoalTracker.Infrastructure.Repositories
{
    public class DailyLogRepository : Repository<DailyGoalLog>, IDailyLogRepository
    {
        public DailyLogRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
