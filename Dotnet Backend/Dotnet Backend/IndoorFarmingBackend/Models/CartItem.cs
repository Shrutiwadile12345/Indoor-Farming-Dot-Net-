using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IndoorFarmingBackend.Models
{
    [Table("cart_items")]
    public class CartItem
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public long CartId { get; set; }

        [ForeignKey("CartId")]
        public virtual Cart? Cart { get; set; }

        public long? ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }

        public long? MarketplaceCropId { get; set; }

        [ForeignKey("MarketplaceCropId")]
        public virtual MarketplaceCrop? MarketplaceCrop { get; set; }

        [Column(TypeName = "varchar(30)")]
        public ItemType ItemType { get; set; }

        public int Quantity { get; set; }

        public double PricePerUnit { get; set; }
    }
}
