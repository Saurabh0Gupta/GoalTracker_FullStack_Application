using GoalTracker.Core.Entities.Base;

namespace GoalTracker.Core.DTOs.Auth
{
    public class AuthResponseDto : BaseEntity
    {
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }
}
