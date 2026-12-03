using System.ComponentModel.DataAnnotations;
using static IronHouse.Data.EntityValidationConstants.SetLog;

namespace IronHouse.ViewModels
{
    public class SetLogFormViewModel
    {
        public int Id { get; set; }

        [Range(WeightMinLength, WeightMaxLength, ErrorMessage = "Weight must be between {1} kg and {2} kg.")]
        [Display(Name = "Weight (kg)")]
        public double WeightKg { get; set; }

        [Range(RepsMinLength, RepsMaxLength, ErrorMessage = "Reps must be between {1} and {2}.")]
        public int Reps { get; set; }

        public int WorkoutLogId { get; set; }

        [Required(ErrorMessage = "Please select an exercise.")]
        [Display(Name = "Exercise")]
        public int ExerciseId { get; set; }
    }
}