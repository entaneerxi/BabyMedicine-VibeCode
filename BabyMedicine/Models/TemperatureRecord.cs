using System.ComponentModel.DataAnnotations;

namespace BabyMedicine.Models
{
    public class TemperatureRecord
    {
        public int Id { get; set; }
        
        [Required]
        public DateTime RecordedAt { get; set; }
        
        [Required]
        [Range(35.0, 42.0, ErrorMessage = "Temperature must be between 35.0?C and 42.0?C")]
        public double Temperature { get; set; }
        
        [StringLength(500)]
        public string? Notes { get; set; }
    }
}