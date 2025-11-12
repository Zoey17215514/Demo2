using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Demo2.Models;

public class DB(DbContextOptions options) : DbContext(options)
{
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed categories
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Electronics" },
            new Category { Id = 2, Name = "Books" }
        );

        // Seed products
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Smartphone", Price = 499.99m, CategoryId = 1 },
            new Product { Id = 2, Name = "Laptop", Price = 899.99m, CategoryId = 1 },
            new Product { Id = 3, Name = "Novel", Price = 19.99m, CategoryId = 2 }
        );
    }
}
public class Category
{
    [Key,MaxLength(4)]
    public int Id { get; set; }                     // Primary Key
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    // Navigation property — one category has many products
    public ICollection<Product> Products { get; set; } = new List<Product>();
}

public class Product
{
    public int Id { get; set; }                     // Primary Key
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }

    // Foreign key to Category
    public int CategoryId { get; set; }
    public Category? Category { get; set; }         // Navigation property
}
