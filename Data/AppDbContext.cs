using Microsoft.EntityFrameworkCore;
using SecureCloudEats.Api.Models;

namespace SecureCloudEats.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<AppUser> Users => Set<AppUser>();
        public DbSet<Restaurant> Restaurants => Set<Restaurant>();
        public DbSet<FoodItem> FoodItems => Set<FoodItem>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<PaymentLog> PaymentLogs => Set<PaymentLog>();
        public DbSet<DeliveryTracking> DeliveryTrackings => Set<DeliveryTracking>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AppUser>()
                .HasIndex(x => x.Email)
                .IsUnique();

            modelBuilder.Entity<Restaurant>()
                .HasIndex(x => new { x.IsActive, x.Name });

            modelBuilder.Entity<FoodItem>()
                .HasIndex(x => new { x.RestaurantId, x.IsAvailable, x.Name });

            modelBuilder.Entity<Order>()
                .HasIndex(x => new { x.UserId, x.CreatedAtUtc });

            modelBuilder.Entity<Order>()
                .HasIndex(x => x.RazorpayPaymentId)
                .IsUnique()
                .HasFilter("[RazorpayPaymentId] IS NOT NULL");

            modelBuilder.Entity<FoodItem>()
                .Property(x => x.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Order>()
                .Property(x => x.TotalAmount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<OrderItem>()
                .Property(x => x.UnitPrice)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Restaurant>()
                .Property(x => x.Latitude)
                .HasColumnType("decimal(10,7)");

            modelBuilder.Entity<Restaurant>()
                .Property(x => x.Longitude)
                .HasColumnType("decimal(10,7)");
            modelBuilder.Entity<Order>()
                .Property(x => x.DeliveryLatitude)
                .HasColumnType("decimal(10,7)");

            modelBuilder.Entity<Order>()
                .Property(x => x.DeliveryLongitude)
                .HasColumnType("decimal(10,7)");


            // FIX: Prevent SQL Server multiple cascade path error

            modelBuilder.Entity<OrderItem>()
                .HasOne(x => x.Order)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(x => x.FoodItem)
                .WithMany()
                .HasForeignKey(x => x.FoodItemId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Order>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Order>()
                .HasOne(x => x.Restaurant)
                .WithMany()
                .HasForeignKey(x => x.RestaurantId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<FoodItem>()
                .HasOne(x => x.Restaurant)
                .WithMany(x => x.FoodItems)
                .HasForeignKey(x => x.RestaurantId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<PaymentLog>()
                .HasOne(x => x.Order)
                .WithMany()
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<DeliveryTracking>()
    .Property(x => x.PickupLatitude)
    .HasColumnType("decimal(10,7)");

            modelBuilder.Entity<DeliveryTracking>()
                .Property(x => x.PickupLongitude)
                .HasColumnType("decimal(10,7)");

            modelBuilder.Entity<DeliveryTracking>()
                .Property(x => x.DropLatitude)
                .HasColumnType("decimal(10,7)");

            modelBuilder.Entity<DeliveryTracking>()
                .Property(x => x.DropLongitude)
                .HasColumnType("decimal(10,7)");

            modelBuilder.Entity<DeliveryTracking>()
                .Property(x => x.CurrentLatitude)
                .HasColumnType("decimal(10,7)");

            modelBuilder.Entity<DeliveryTracking>()
                .Property(x => x.CurrentLongitude)
                .HasColumnType("decimal(10,7)");

            modelBuilder.Entity<DeliveryTracking>()
                .HasOne(x => x.Order)
                .WithMany()
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
