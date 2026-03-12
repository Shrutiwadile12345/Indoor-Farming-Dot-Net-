using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IndoorFarmingBackend.Models
{
    [Table("environment_records")]
    public class EnvironmentRecord
    {
        [Key]
        public long Id { get; set; }

        public long? UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [StringLength(255)]
        public string? CropType { get; set; }

        public double Temperature { get; set; }
        public double Humidity { get; set; }
        public double Moisture { get; set; }
        public double LightIntensity { get; set; }

        [StringLength(2000)]
        public string? AiSuggestion { get; set; }

        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
    }
}
