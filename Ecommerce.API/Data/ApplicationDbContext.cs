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
    }
}