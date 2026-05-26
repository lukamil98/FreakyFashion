using FreakyFashion.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FreakyFashion.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<ProductCategory> ProductCategories { get; set; }
    public DbSet<CartItem> CartItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure composite key for join table
        modelBuilder.Entity<ProductCategory>()
            .HasKey(pc => new { pc.ProductId, pc.CategoryId });

        modelBuilder.Entity<ProductCategory>()
            .HasOne(pc => pc.Product)
            .WithMany(p => p.ProductCategories)
            .HasForeignKey(pc => pc.ProductId);

        modelBuilder.Entity<ProductCategory>()
            .HasOne(pc => pc.Category)
            .WithMany(c => c.ProductCategories)
            .HasForeignKey(pc => pc.CategoryId);

        // Configure decimal precision
        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasColumnType("decimal(18,2)");

        // Seed data
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "T-Shirts", Image = "/images/t-shirt.png", UrlSlug = "t-shirts" },
            new Category { Id = 2, Name = "Hoodies", Image = "/images/hoodie.png", UrlSlug = "hoodies" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Svart T-Shirt", Description = "En snygg svart t-shirt", Price = 199, Image = "/images/svart-t-shirt.png", UrlSlug = "svart-t-shirt" },
            new Product { Id = 2, Name = "Vit T-Shirt", Description = "En klassisk vit t-shirt", Price = 179, Image = "/images/vit-t-shirt.png", UrlSlug = "vit-t-shirt" },
            new Product { Id = 3, Name = "Grå Hoodie", Description = "Mysig grå hoodie", Price = 399, Image = "/images/gra-hoodie.png", UrlSlug = "gra-hoodie" }
        );

        modelBuilder.Entity<ProductCategory>().HasData(
            new ProductCategory { ProductId = 1, CategoryId = 1 },
            new ProductCategory { ProductId = 2, CategoryId = 1 },
            new ProductCategory { ProductId = 3, CategoryId = 2 }
        );
    }
}
