using GoalTracker.Core.Entities;
using GoalTracker.Core.Interfaces;
using GoalTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GoalTracker.Infrastructure.Repositories
{
    public class GoalRepository : Repository<Goal>, IGoalRepository
    {
        public GoalRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Goal>> GetActiveGoalsByUserIdAsync(Guid userId)
        {
            return await _dbSet
                .Where(g => g.UserId == userId && g.IsActive)
                .OrderByDescending(g => g.CreatedAt)
                .ToListAsync(); 
        }

        public async Task<Goal?> GetGoalWithLogsAsync(Guid goalId, Guid userId)
        {
            return await _dbSet
                .Include(g => g.DailyLogs)
                .FirstOrDefaultAsync(g => g.Id == goalId && g.UserId == userId);
        }

        public async Task<int> GetActiveGoalCountByUserIdAsync(Guid userId)
        {
            return await _dbSet
                .CountAsync(g => g.UserId == userId && g.IsActive);
        }

        public async Task<IEnumerable<Goal>> GetGoalByUserIdAsync(Guid userId)
        {
            return await _dbSet.Where(x => x.UserId == userId).ToListAsync();
        }

        public async Task<IEnumerable<Goal>> GetAllGoalsWithLogsAsync(Guid userId)
        {
            return await _dbSet
                .Include(g => g.DailyLogs)
                .Where(g => g.UserId == userId && g.IsActive)
                .ToListAsync();
        }
    }
}
