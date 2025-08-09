using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BabyMedicine.Models
{
    public class MedicineRecord
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        [Display(Name = "Medicine Name")]
        public string MedicineName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        [Display(Name = "Dosage")]
        public string Dosage { get; set; } = string.Empty;
        
        [Required]
        [Display(Name = "Administered At")]
        public DateTime AdministeredAt { get; set; }
        
        [Required]
        [Display(Name = "Duration (hours)")]
        [Range(0, 24, ErrorMessage = "Duration must be between 0 and 24 hours")]
        public int DurationHours { get; set; }
        
        [Display(Name = "Effective Until")]
        [NotMapped] // This tells EF Core not to map this property to a database column
        public DateTime EffectiveUntil => AdministeredAt.AddHours(DurationHours);
        
        [StringLength(500)]
        public string? Notes { get; set; }
    }
}