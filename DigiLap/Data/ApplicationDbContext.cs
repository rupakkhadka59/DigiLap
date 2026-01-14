using DigiLap.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;

namespace DigiLap.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }

        public DbSet<User> Users { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<Cart> Carts { get; set; }

        public DbSet<CartItem> CartItems { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2");
            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasColumnType("decimal(18,2");
            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.UnitPrice)
                .HasColumnType("decimal(18,2");


            //Categories

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Ultrabook", Description = "Thin and Light laptops" },
                new Category { Id = 2, Name = "Gaming", Description = "High-Perfomance laptops" },
                new Category { Id = 3, Name = "Business", Description = "Suitable for Business" },
                new Category { Id = 4, Name = "Budget", Description = "Buget friendy value for money" },
                new Category { Id = 5, Name = "Professionals", Description = "High-end Professional laptops" }
                );

            //Products

            modelBuilder.Entity<Product>().HasData(
                                new Product
                                {
                                    Id = 1,
                                    Name = "Dell XPS 13",
                                    Brand = "Dell",
                                    Price = 1299.99M,
                                    CategoryId = 1,
                                    Processor = "Intel i7-13700H",
                                    RAM = "16GB",
                                    Storage = "512GB SSD",
                                    ScreenSize = "13.4\"",
                                    StockQuantity = 15,
                                    ImageUrl = "/images/dell-xps-13.jpg"
                                },
                new Product
                {
                    Id = 2,
                    Name = "MacBook Pro 14\"",
                    Brand = "Apple",
                    Price = 1999.99M,
                    CategoryId = 5,
                    Processor = "Apple M3 Pro",
                    RAM = "16GB",
                    Storage = "512GB SSD",
                    ScreenSize = "14.2\"",
                    StockQuantity = 10,
                    ImageUrl = "/images/macbook-pro.jpg"
                },
                new Product
                {
                    Id = 3,
                    Name = "ASUS ROG Strix G15",
                    Brand = "ASUS",
                    Price = 1799.99M,
                    CategoryId = 2,
                    Processor = "AMD Ryzen 9",
                    RAM = "32GB",
                    Storage = "1TB SSD",
                    ScreenSize = "15.6\"",
                    StockQuantity = 8,
                    ImageUrl = "/images/asus-rog.jpg"
                },
                new Product
                {
                    Id = 4,
                    Name = "HP Pavilion 15",
                    Brand = "HP",
                    Price = 699.99M,
                    CategoryId = 4,
                    Processor = "Intel i5-12500H",
                    RAM = "8GB",
                    Storage = "256GB SSD",
                    ScreenSize = "15.6\"",
                    StockQuantity = 25,
                    ImageUrl = "/images/hp-pavilion.jpg"
                },
                new Product
                {
                    Id = 5,
                    Name = "Lenovo ThinkPad X1",
                    Brand = "Lenovo",
                    Price = 1499.99M,
                    CategoryId = 3,
                    Processor = "Intel i7-13700H",
                    RAM = "16GB",
                    Storage = "1TB SSD",
                    ScreenSize = "14\"",
                    StockQuantity = 12,
                    ImageUrl = "/images/thinkpad-x1.jpg"
                }
                );
        }
    }
}
