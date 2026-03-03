using Microsoft.EntityFrameworkCore;
using GoalTracker.Core.Entities;

namespace GoalTracker.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Goal> Goals { get; set; }
        public DbSet<DailyGoalLog> DailyGoalLogs { get; set; }
    }
}
