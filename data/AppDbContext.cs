using AssetManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AssetManagement.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Asset> Assets { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Laptops" },
            new Category { Id = 2, Name = "Monitors" },
            new Category { Id = 3, Name = "Accessories" }
        );
    }
}