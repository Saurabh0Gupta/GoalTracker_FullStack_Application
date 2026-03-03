using GoalTracker.Core.Resources;
using System.ComponentModel.DataAnnotations;

namespace GoalTracker.Core.DTOs.DailyGoalLog
{
    public class CreateDailyGoalLogDto
    {
        [StringLength(200, ErrorMessageResourceName = "NoteLength", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string? Notes { get; set; }

        [Required(ErrorMessageResourceName = "GoalIdRequired", ErrorMessageResourceType = typeof(ValidationMessages))]
        public Guid GoalId { get; set; }

        [Required(ErrorMessageResourceName = "RatingRequired", ErrorMessageResourceType = typeof(ValidationMessages))]
        [Range(1, 5, ErrorMessageResourceName = "RatingLength", ErrorMessageResourceType = typeof(ValidationMessages))]
        public int Rating { get; set; }
    }

    public class UpdateDailyGoalLogDto
    {
        [StringLength(200, ErrorMessageResourceName = "NoteLength", ErrorMessageResourceType = typeof(ValidationMessages))]
        public string? Notes { get; set; }

        [Required(ErrorMessageResourceName = "GoalIdRequired", ErrorMessageResourceType = typeof(ValidationMessages))]
        public Guid GoalId { get; set; }

        [Required(ErrorMessageResourceName = "RatingRequired", ErrorMessageResourceType = typeof(ValidationMessages))]
        [Range(1, 5, ErrorMessageResourceName = "RatingLength", ErrorMessageResourceType = typeof(ValidationMessages))]
        public int Rating { get; set; }
    }
}
