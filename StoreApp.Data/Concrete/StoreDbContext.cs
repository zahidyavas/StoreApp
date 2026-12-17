using System;
using Microsoft.EntityFrameworkCore;

namespace StoreApp.Data.Concrete;

public class StoreDbContext : DbContext
{
    public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();

    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);


        modelBuilder.Entity<Product>()
            .HasMany(p => p.Categories)
            .WithMany(c => c.Products)
            .UsingEntity<ProductCategory>();
        
        modelBuilder.Entity<Category>()
            .HasIndex(u => u.Url)
            .IsUnique();

        modelBuilder.Entity<Product>().HasData(
            new Product {
                Id = 1, 
                Name = "Apple iPhone 15", 
                Description = "The latest iPhone model with advanced features and improved performance.", 
                Price = 999.99m, 
            },
            new Product {
                Id = 2, 
                Name = "Samsung Galaxy S23", 
                Description = "A high-end Android smartphone with a stunning display and powerful camera.", 
                Price = 899.99m, 
            },
            new Product {
                Id = 3, 
                Name = "Sony WH-1000XM4", 
                Description = "Noise-canceling wireless headphones with exceptional sound quality.", 
                Price = 349.99m, 
            },
            new Product {
                Id = 4, 
                Name = "Dell XPS 13", 
                Description = "A premium ultrabook with a sleek design and excellent performance.", 
                Price = 1199.99m, 
            },
            new Product {
                Id = 5, 
                Name = "Apple MacBook Pro", 
                Description = "A powerful laptop with a high-resolution Retina display and long battery life.", 
                Price = 1999.99m, 
            },
            new Product {
                Id = 6, 
                Name = "Google Pixel 7", 
                Description = "A flagship Android smartphone with a clean interface and great camera capabilities.", 
                Price = 799.99m, 
            }
        );

        modelBuilder.Entity<Category>().HasData(
            new Category {
                Id = 1, 
                Name = "Telefon", 
                Url = "telefon"
            },
            new Category {
                Id = 2, 
                Name = "Laptop", 
                Url = "laptop"
            },
            new Category {
                Id = 3, 
                Name = "Kulaklık", 
                Url = "kulaklık"
            }
        );

        modelBuilder.Entity<ProductCategory>().HasData(
            new ProductCategory { ProductId = 1, CategoryId = 1 },
            new ProductCategory { ProductId = 2, CategoryId = 1 },
            new ProductCategory { ProductId = 3, CategoryId = 3 },
            new ProductCategory { ProductId = 4, CategoryId = 2 },
            new ProductCategory { ProductId = 5, CategoryId = 2 },
            new ProductCategory { ProductId = 6, CategoryId = 1 }
        );
    }
}
