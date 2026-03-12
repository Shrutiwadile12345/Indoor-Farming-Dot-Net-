using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IndoorFarmingBackend.Models
{
    [Table("admin_action_logs")]
    public class AdminActionLog
    {
        [Key]
        public long Id { get; set; }

        public long? AdminId { get; set; }

        [ForeignKey("AdminId")]
        public virtual User? Admin { get; set; }

        [Required]
        [StringLength(255)]
        public string Action { get; set; } = string.Empty;

        [StringLength(255)]
        public string? TargetEntity { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
