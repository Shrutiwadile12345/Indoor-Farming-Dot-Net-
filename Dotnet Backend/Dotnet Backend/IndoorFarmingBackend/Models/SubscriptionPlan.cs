using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IndoorFarmingBackend.Models
{
    [Table("subscription_plans")]
    public class SubscriptionPlan
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty;

        public double Price { get; set; }
        public int DurationInDays { get; set; }

        [StringLength(1000)]
        public string? Features { get; set; }

        public bool IsActive { get; set; }
    }
}
