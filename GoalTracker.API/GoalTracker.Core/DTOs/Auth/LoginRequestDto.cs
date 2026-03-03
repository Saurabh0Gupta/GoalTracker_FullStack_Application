using GoalTracker.Core.Resources;
using System.ComponentModel.DataAnnotations;

namespace GoalTracker.Core.DTOs.Auth
{
    public class LoginRequestDto
    {
        [Required(ErrorMessageResourceName = "EmailRequired", ErrorMessageResourceType = typeof(ValidationMessages))]
        [EmailAddress(ErrorMessageResourceName = "InvalidEmail", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessageResourceName = "PasswordRequired", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string Password { get; set; } = string.Empty;
    }
}
