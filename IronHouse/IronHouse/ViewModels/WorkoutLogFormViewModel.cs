using System.ComponentModel.DataAnnotations;
using static IronHouse.Data.EntityValidationConstants.WorkoutLog;

namespace IronHouse.ViewModels
{
    public class WorkoutLogFormViewModel
    {
        public int Id { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Workout type is required.")]
        [StringLength(WorkoutTypeMaxLength, MinimumLength = WorkoutTypeMinLength)]
        [Display(Name = "Workout Type")]
        public string WorkoutType { get; set; } = string.Empty;

        [Range(DurationMinLength, DurationMaxLength, ErrorMessage = "Duration must be between {1} and {2} minutes.")]
        public int Duration { get; set; }

        [Range(CaloriesBurnedMinLength, CaloriesBurnedMaxLength, ErrorMessage = "Calories must be between {1} and {2}.")]
        [Display(Name = "Calories Burned")]
        public int? CaloriesBurned { get; set; }

        [StringLength(NotesMaxLength)]
        public string? Notes { get; set; }
    }
}