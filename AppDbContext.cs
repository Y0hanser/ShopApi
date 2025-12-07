using Microsoft.EntityFrameworkCore;
using ShopApi.Entities;

namespace ShopApi.Data;

public class AppDbContext : DbContext
{
    // Конструктор передает настройки (строку подключения) в базовый класс
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Наша таблица Products
    public DbSet<Product> Products { get; set; }
}