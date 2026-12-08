using Ecommerce.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Database tables
    public DbSet<Category> Categories { get; set; }
  public DbSet<Product> Products { get; set; }
  public DbSet<User> Users { get; set; }

  // Entity configurations
  protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Category configuration
        modelBuilder.Entity<Category>(entity =>
        {
            // Primary Key
            entity.HasKey(c => c.CategoryId);

            // Category Name
            entity.Property(c => c.CategoryName)
                  .IsRequired()
                  .HasMaxLength(100);

            // Unique Category Name
            entity.HasIndex(c => c.CategoryName)
                  .IsUnique();

            // Description
            entity.Property(c => c.Description)
                  .HasMaxLength(500);

            // IsActive
            entity.Property(c => c.IsActive)
                  .IsRequired();
        });

    modelBuilder.Entity<Product>(entity =>
    {
      entity.HasKey(p => p.ProductId);

      entity.Property(p => p.ProductName)
            .IsRequired()
            .HasMaxLength(150);

      entity.Property(p => p.Description)
            .HasMaxLength(500);

      entity.Property(p => p.Price)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

      entity.Property(p => p.StockQuantity)
            .IsRequired();

      entity.Property(p => p.IsActive)
            .IsRequired();

      entity.HasOne(p => p.Category)
            .WithMany()
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    });
    // User configuration
    modelBuilder.Entity<User>(entity =>
    {
      entity.HasKey(u => u.UserId);

      entity.Property(u => u.Name)
            .IsRequired()
            .HasMaxLength(100);

      entity.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(256);

      entity.HasIndex(u => u.Email)
            .IsUnique();

      entity.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(500);

      entity.Property(u => u.Role)
            .IsRequired()
            .HasMaxLength(20);

      entity.Property(u => u.IsActive)
            .IsRequired();
    });

  }
}
