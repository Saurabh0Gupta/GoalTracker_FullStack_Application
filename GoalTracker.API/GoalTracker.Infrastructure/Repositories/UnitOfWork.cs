using GoalTracker.Core.Interfaces;
using GoalTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;


namespace GoalTracker.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction? _transaction;

        public IUserRepository Users { get; }
        public IGoalRepository Goals { get; }
        public IDailyLogRepository DailyGoalLogs { get; }

        public UnitOfWork(
            ApplicationDbContext context,
            IUserRepository userRepository,
            IGoalRepository goalRepository,
            IDailyLogRepository dailyLogRepository)
        {
            _context = context;
            Users = userRepository;
            Goals = goalRepository;
            DailyGoalLogs = dailyLogRepository;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}