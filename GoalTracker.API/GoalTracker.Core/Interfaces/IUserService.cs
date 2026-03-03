using GoalTracker.Core.DTOs.User;

namespace GoalTracker.Core.Interfaces
{
    public interface IUserService
    {
        Task<UserDto> GetUserByIdAsync(Guid UserId);
        Task CompleteOnboardingAsync(Guid userId);
    }
}
