using Microsoft.EntityFrameworkCore;
using ProductsApp.Models;

namespace ProductsApp.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(p => p.Price).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1,
                Name = "Wireless Ergonomic Mouse",
                Description = "Compact 2.4GHz wireless mouse with silent clicks and adjustable DPI.",
                Category = "Electronics",
                Price = 29.99m,
                StockQuantity = 45,
                IsAvailable = true,
                CreatedAt = new DateTime(2026, 1, 10, 9, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 2,
                Name = "Mechanical Keyboard",
                Description = "Tenkeyless mechanical keyboard with tactile brown switches and white backlight.",
                Category = "Electronics",
                Price = 79.50m,
                StockQuantity = 18,
                IsAvailable = true,
                CreatedAt = new DateTime(2026, 1, 12, 11, 30, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 3,
                Name = "Hardcover Lab Notebook",
                Description = "A5 grid-ruled notebook with 192 acid-free pages for lab notes and diagrams.",
                Category = "Stationery",
                Price = 14.25m,
                StockQuantity = 120,
                IsAvailable = true,
                CreatedAt = new DateTime(2026, 1, 15, 14, 15, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 4,
                Name = "USB-C Docking Hub",
                Description = "7-in-1 adapter with HDMI 4K output, USB 3.0 ports, SD card reader, and 100W PD.",
                Category = "Accessories",
                Price = 49.00m,
                StockQuantity = 0,
                IsAvailable = false,
                CreatedAt = new DateTime(2026, 1, 18, 16, 45, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 5,
                Name = "Adjustable Laptop Stand",
                Description = "Foldable aluminum stand for ergonomic eye-level viewing and better airflow.",
                Category = "Furniture",
                Price = 34.75m,
                StockQuantity = 27,
                IsAvailable = true,
                CreatedAt = new DateTime(2026, 1, 20, 8, 20, 0, DateTimeKind.Utc)
            }
        );
    }
}
