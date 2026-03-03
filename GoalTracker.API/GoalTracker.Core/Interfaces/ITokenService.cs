using GoalTracker.Core.Entities;

namespace GoalTracker.Core.Interfaces
{
    public interface ITokenService
    {
        string GenerateAccessToken(User user);
        string GenerateRefreshToken();
        int? ValidateAccessToken(string token);
        bool ValidateRefreshToken(string refreshToken);
    }
}
