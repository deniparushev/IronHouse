using System.ComponentModel.DataAnnotations;

namespace IronHouse.ViewModels
{
    public class BodyMeasurementFormViewModel
    {
        public int Id { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        [Required]
        [Range(30, 350, ErrorMessage = "Weight must be between {1} and {2} kg.")]
        [Display(Name = "Weight (kg)")]
        public double WeightKg { get; set; }

        [Range(2, 70, ErrorMessage = "Body fat must be between {1}% and {2}%.")]
        [Display(Name = "Body Fat (%)")]
        public double? BodyFatPercentage { get; set; }

        [Range(50, 250, ErrorMessage = "Chest measurement must be between {1} and {2} cm.")]
        [Display(Name = "Chest (cm)")]
        public double? ChestCm { get; set; }

        [Range(40, 250, ErrorMessage = "Waist measurement must be between {1} and {2} cm.")]
        [Display(Name = "Waist (cm)")]
        public double? WaistCm { get; set; }

        [Range(15, 80, ErrorMessage = "Arms measurement must be between {1} and {2} cm.")]
        [Display(Name = "Arms (cm)")]
        public double? ArmsCm { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}