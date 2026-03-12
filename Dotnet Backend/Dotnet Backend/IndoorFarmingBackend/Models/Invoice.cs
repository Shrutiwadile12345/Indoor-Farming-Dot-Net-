using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IndoorFarmingBackend.Models
{
    [Table("invoices")]
    public class Invoice
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public long OrderId { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order? Order { get; set; }

        [Required]
        [StringLength(255)]
        public string InvoiceNumber { get; set; } = string.Empty;

        public DateOnly InvoiceDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);

        public string? PdfUrl { get; set; }
    }
}
