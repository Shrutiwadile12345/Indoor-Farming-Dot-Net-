using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IndoorFarmingBackend.Models
{
    [Table("vendor_products")]
    public class Product
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public long VendorId { get; set; }

        [ForeignKey("VendorId")]
        public virtual User? Vendor { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public double Price { get; set; }

        [Required]
        public int StockQuantity { get; set; }

        [Column(TypeName = "varchar(30)")]
        public ProductCategory Category { get; set; }
    }
}
