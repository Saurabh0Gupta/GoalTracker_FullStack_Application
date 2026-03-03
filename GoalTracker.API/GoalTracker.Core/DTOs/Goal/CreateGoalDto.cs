using System.ComponentModel.DataAnnotations;
using GoalTracker.Core.Resources;

namespace GoalTracker.Core.DTOs.Goal
{
    public class CreateGoalDto
    {
        [Required(ErrorMessageResourceName = "TitleRequired", ErrorMessageResourceType = typeof(ValidationMessages))]
        [StringLength(200, MinimumLength = 3, ErrorMessageResourceName = "TitleLength", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string Title { get; set; } = string.Empty;

        [StringLength(500, MinimumLength = 3, ErrorMessageResourceName = "DiscriptionLength", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string? Description { get; set; }
    }

    public class UpdateGoalDto
    {
        [Required(ErrorMessageResourceName = "TitleRequired", ErrorMessageResourceType = typeof(ValidationMessages))]
        [StringLength(200, MinimumLength = 3, ErrorMessageResourceName = "TitleLength", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string Title { get; set; } = string.Empty;

        [StringLength(500, MinimumLength = 3, ErrorMessageResourceName = "DiscriptionLength", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string? Description { get; set; }
    }
}
