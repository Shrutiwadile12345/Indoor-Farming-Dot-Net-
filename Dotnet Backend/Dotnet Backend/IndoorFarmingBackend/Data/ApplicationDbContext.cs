using IndoorFarmingBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace IndoorFarmingBackend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Crop> Crops { get; set; }
        public DbSet<MarketplaceCrop> MarketplaceCrops { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<EnvironmentRecord> EnvironmentRecords { get; set; }
        public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
        public DbSet<UserSubscription> UserSubscriptions { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<OtpVerification> OtpVerifications { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<AdminActionLog> AdminActionLogs { get; set; }
        public DbSet<VendorRequest> VendorRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure enums as strings
            modelBuilder.Entity<User>().Property(u => u.Role).HasConversion<string>();
            modelBuilder.Entity<Product>().Property(p => p.Category).HasConversion<string>();
            modelBuilder.Entity<Order>().Property(o => o.OrderType).HasConversion<string>();
            modelBuilder.Entity<Order>().Property(o => o.OrderStatus).HasConversion<string>();
            modelBuilder.Entity<MarketplaceCrop>().Property(m => m.Status).HasConversion<string>();
            modelBuilder.Entity<CartItem>().Property(c => c.ItemType).HasConversion<string>();

            // Unique email for User
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

            // Seed Subscription Plans
            modelBuilder.Entity<SubscriptionPlan>().HasData(
                new SubscriptionPlan { Id = 1, Name = "Basic", Price = 499, DurationInDays = 30, Features = "Marketplace Access, Basic Monitoring", IsActive = true },
                new SubscriptionPlan { Id = 2, Name = "Premium", Price = 999, DurationInDays = 30, Features = "Marketplace Access, AI Suggestions, Priority Support", IsActive = true }
            );
        }

    }
}
