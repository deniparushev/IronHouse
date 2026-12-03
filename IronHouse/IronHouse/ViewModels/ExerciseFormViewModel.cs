using System.ComponentModel.DataAnnotations;
using static IronHouse.Data.EntityValidationConstants.Exercise;

namespace IronHouse.ViewModels
{
    public class ExerciseFormViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(NameMaxLength)]
        [MinLength(NameMinLength)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(MuscleGroupMaxLength)]
        [MinLength(MuscleGroupMinLength)]
        [Display(Name = "Muscle Group")]
        public string MuscleGroup { get; set; } = string.Empty;

        [StringLength(DescriptionMaxLength)]
        public string? Description { get; set; }
    }
}