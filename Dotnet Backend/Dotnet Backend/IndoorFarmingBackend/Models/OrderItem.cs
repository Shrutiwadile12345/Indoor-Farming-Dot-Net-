using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IndoorFarmingBackend.Models
{
    [Table("order_items")]
    public class OrderItem
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public long OrderId { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order? Order { get; set; }

        public long? ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }

        public long? MarketplaceCropId { get; set; }

        [ForeignKey("MarketplaceCropId")]
        public virtual MarketplaceCrop? MarketplaceCrop { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public double PricePerUnit { get; set; }

        [Required]
        public double TotalPrice { get; set; }
    }
}
