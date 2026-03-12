using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IndoorFarmingBackend.Models
{
    [Table("marketplace_crops")]
    public class MarketplaceCrop
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public long FarmerId { get; set; }

        [ForeignKey("FarmerId")]
        public virtual User? Farmer { get; set; }

        [Required]
        [StringLength(255)]
        public string CropName { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public double PricePerKg { get; set; }

        [Required]
        public double AvailableQuantityKg { get; set; }

        [StringLength(100)]
        public string? Quality { get; set; }

        [StringLength(100)]
        public string? HarvestDate { get; set; }

        [Column(TypeName = "varchar(30)")]
        public ListingStatus Status { get; set; }

        public DateTime ListedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
