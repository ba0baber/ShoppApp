using Microsoft.EntityFrameworkCore;
using BlazorServer.Models;

namespace BlazorServer.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed data для тестирования
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Ноутбук Acer Aspire 5", Description = "Intel Core i5, 8GB RAM, 256GB SSD", Price = 45990m, Quantity = 12, Category = "Ноутбуки", IsActive = true },
            new Product { Id = 2, Name = "Смартфон Samsung Galaxy A54", Description = "6.4\", 128GB, Android 13", Price = 29999m, Quantity = 35, Category = "Смартфоны", IsActive = true },
            new Product { Id = 3, Name = "Наушники Sony WH-1000XM5", Description = "Беспроводные, ANC, 30ч работы", Price = 18500m, Quantity = 8, Category = "Аудио", IsActive = true },
            new Product { Id = 4, Name = "Клавиатура Logitech MX Keys", Description = "Беспроводная, подсветка, мультиустройство", Price = 9990m, Quantity = 20, Category = "Периферия", IsActive = true },
            new Product { Id = 5, Name = "Монитор LG 27UP850-W", Description = "27\", 4K IPS, USB-C 96W", Price = 39900m, Quantity = 5, Category = "Мониторы", IsActive = false }
        );
    }
}
