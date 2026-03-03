using GoalTracker.Core.Resources;
using System.ComponentModel.DataAnnotations;

namespace GoalTracker.Core.DTOs.Auth
{
    public class RegisterRequestDto
    {
        [Required(ErrorMessageResourceName = "FirstNameRequired", ErrorMessageResourceType = typeof(ValidationMessages))]
        [StringLength(100, ErrorMessageResourceName = "FirstNameMaxLength", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessageResourceName = "LastNameRequired", ErrorMessageResourceType = typeof(ValidationMessages))]
        [StringLength(100, ErrorMessageResourceName = "LastNameMaxLength", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessageResourceName = "EmailRequired", ErrorMessageResourceType = typeof(ValidationMessages))]
        [EmailAddress(ErrorMessageResourceName = "InvalidEmail", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessageResourceName = "PasswordRequired", ErrorMessageResourceType = typeof(ValidationMessages))]
        [StringLength(100, MinimumLength = 8, ErrorMessageResourceName = "PasswordMinLength", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessageResourceName = "ConfirmPasswordRequired", ErrorMessageResourceType = typeof(ValidationMessages))]
        [Compare("Password", ErrorMessageResourceName = "PasswordsDoNotMatch", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
