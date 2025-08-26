using MiniCRM.Models;
using Microsoft.EntityFrameworkCore;

namespace MiniCRM.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Конфигурация отношений
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId);

            // Начальные данные
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1,
                              Name = "Ноутбук",
                              Description = "Игровой ноутбук", 
                              Price = 1500, 
                              StockQuantity = 10 
                            },

                new Product { Id = 2, 
                              Name = "Мышь",
                              Description = "Беспроводная мышь", 
                              Price = 50,
                              StockQuantity = 100 
                            },

                new Product { Id = 3,
                              Name = "Клавиатура",
                              Description = "Механическая клавиатура", 
                              Price = 120,
                              StockQuantity = 50 
                            }
            );
        }
    }
}
