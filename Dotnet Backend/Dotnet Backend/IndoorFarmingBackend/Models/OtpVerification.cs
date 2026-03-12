using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IndoorFarmingBackend.Models
{
    [Table("otp_verifications")]
    public class OtpVerification
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string Otp { get; set; } = string.Empty;

        public DateTime ExpiryTime { get; set; }
        public bool IsUsed { get; set; }
    }
}
