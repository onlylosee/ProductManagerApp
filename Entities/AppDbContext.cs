using System;
using System.IO;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace ProductManagerApp.Entities;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Product> Products { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connectionString = ReadConnectionString();
        optionsBuilder.UseFirebird(connectionString);
    }

    private static string ReadConnectionString()
    {
        // Ищем appsettings.json рядом с exe
        var basePath = AppContext.BaseDirectory;
        var configPath = Path.Combine(basePath, "appsettings.json");

        if (File.Exists(configPath))
        {
            var json = File.ReadAllText(configPath);
            var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("ConnectionString", out var cs))
            {
                return cs.GetString()!;
            }
        }

        // Фоллбэк если файла нет
        return "DataSource=localhost;Port=3050;Database=productmanager.fdb;Username=sysdba;Password=masterkey";
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("USERS");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Login).IsUnique();
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("PRODUCT");
            entity.HasKey(e => e.ProductArticle);
        });
    }
}
