using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IndoorFarmingBackend.Models
{
    [Table("orders")]
    public class Order
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public long BuyerId { get; set; }

        [ForeignKey("BuyerId")]
        public virtual User? Buyer { get; set; }

        [Column(TypeName = "varchar(30)")]
        public OrderType OrderType { get; set; }

        public double TotalAmount { get; set; }

        [Column(TypeName = "varchar(30)")]
        public OrderStatus OrderStatus { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        public virtual ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

        public string? RazorpayOrderId { get; set; }
        public string? RazorpayPaymentId { get; set; }
        public bool IsPaid { get; set; }
    }
}
