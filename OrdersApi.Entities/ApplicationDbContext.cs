using Microsoft.EntityFrameworkCore;

namespace OrdersApi.Entities
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Order entity
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(o => o.OrderId);
                entity.Property(o => o.OrderNumber).IsRequired().HasMaxLength(50);
                entity.Property(o => o.CustomerName).IsRequired().HasMaxLength(50);
                entity.Property(o => o.OrderDate).IsRequired();
                entity.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");

                // One-to-many relationship
                entity.HasMany(o => o.OrderItems)
                      .WithOne(oi => oi.Order)
                      .HasForeignKey(oi => oi.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure OrderItem entity
            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(oi => oi.OrderItemId);
                entity.Property(oi => oi.ProductName).IsRequired().HasMaxLength(50);
                entity.Property(oi => oi.UnitPrice).HasColumnType("decimal(18,2)");
                entity.Property(oi => oi.TotalPrice).HasColumnType("decimal(18,2)");
            });

            // Seed data
            SeedData(modelBuilder);
        }

        private static void SeedData(ModelBuilder modelBuilder)
        {
            var order1Id = Guid.Parse("f4816224-70d6-4491-ac52-34f298ace16f");
            var order2Id = Guid.Parse("735886c0-faf3-49ca-9776-8a20b756f1cb");

            modelBuilder.Entity<Order>().HasData(
                new Order
                {
                    OrderId = order1Id,
                    OrderNumber = $"Order_{DateTime.Now.Year}_1",
                    CustomerName = "John Doe",
                    OrderDate = new DateTime(2024, 1, 14, 10, 30, 0, DateTimeKind.Utc),
                    TotalAmount = 66.5m
                },
                new Order
                {
                    OrderId = order2Id,
                    OrderNumber = $"Order_{DateTime.Now.Year}_2",
                    CustomerName = "Jane Smith",
                    OrderDate = new DateTime(2024, 1, 14, 11, 45, 0, DateTimeKind.Utc),
                    TotalAmount = 225.8m
                }
            );

            modelBuilder.Entity<OrderItem>().HasData(
                new OrderItem
                {
                    OrderItemId = Guid.Parse("d20882df-7fca-4ee8-88bb-37d2fc75e63f"),
                    OrderId = order1Id,
                    ProductName = "Product A",
                    Quantity = 2,
                    UnitPrice = 10.0m,
                    TotalPrice = 20.0m
                },
                new OrderItem
                {
                    OrderItemId = Guid.Parse("2e27b6a4-469d-4d7f-8b8b-54af129675fd"),
                    OrderId = order1Id,
                    ProductName = "Product B",
                    Quantity = 3,
                    UnitPrice = 15.5m,
                    TotalPrice = 46.5m
                },
                new OrderItem
                {
                    OrderItemId = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890"),
                    OrderId = order2Id,
                    ProductName = "Product C",
                    Quantity = 4,
                    UnitPrice = 25.0m,
                    TotalPrice = 100.0m
                },
                new OrderItem
                {
                    OrderItemId = Guid.Parse("b2c3d4e5-f6a7-8901-bcde-f12345678901"),
                    OrderId = order2Id,
                    ProductName = "Product D",
                    Quantity = 5,
                    UnitPrice = 25.16m,
                    TotalPrice = 125.8m
                }
            );
        }
    }
}