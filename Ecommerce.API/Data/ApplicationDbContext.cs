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

  public DbSet<Cart> Carts { get; set; }

  public DbSet<CartItem> CartItems { get; set; }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    // Category Configuration
    modelBuilder.Entity<Category>(entity =>
    {
      entity.HasKey(c => c.CategoryId);

      entity.Property(c => c.CategoryName)
            .IsRequired()
            .HasMaxLength(100);

      entity.HasIndex(c => c.CategoryName)
            .IsUnique();

      entity.Property(c => c.Description)
            .HasMaxLength(500);

      entity.Property(c => c.IsActive)
            .IsRequired();
    });

    // Product Configuration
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

    // User Configuration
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

    // Cart Configuration
    modelBuilder.Entity<Cart>(entity =>
    {
      entity.HasKey(c => c.CartId);

      // One User can have one Cart
      entity.HasOne(c => c.User)
            .WithOne()
            .HasForeignKey<Cart>(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

      // Ensure one cart per user
      entity.HasIndex(c => c.UserId)
            .IsUnique();
    });

    // CartItem Configuration
    modelBuilder.Entity<CartItem>(entity =>
    {
      entity.HasKey(ci => ci.CartItemId);

      entity.Property(ci => ci.Quantity)
            .IsRequired();

      entity.Property(ci => ci.UnitPrice)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

      // One Cart can contain many CartItems
      entity.HasOne(ci => ci.Cart)
            .WithMany(c => c.CartItems)
            .HasForeignKey(ci => ci.CartId)
            .OnDelete(DeleteBehavior.Cascade);

      // One Product can appear in many CartItems
      entity.HasOne(ci => ci.Product)
            .WithMany()
            .HasForeignKey(ci => ci.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    });
  }
}
