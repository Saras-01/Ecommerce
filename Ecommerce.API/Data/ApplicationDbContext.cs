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

  public DbSet<User> Users { get; set; }
  public DbSet<Category> Categories { get; set; }
  public DbSet<Product> Products { get; set; }
  public DbSet<Cart> Carts { get; set; }
  public DbSet<CartItem> CartItems { get; set; }
  public DbSet<Order> Orders { get; set; }
  public DbSet<OrderItem> OrderItems { get; set; }
  public DbSet<Payment> Payments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    // User Configuration
    modelBuilder.Entity<User>(entity =>
    {
      entity.HasKey(u => u.UserId);

      entity.Property(u => u.Name)
            .IsRequired()
            .HasMaxLength(100);

      entity.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(150);

      entity.HasIndex(u => u.Email)
            .IsUnique();
    });

    // Category Configuration
    modelBuilder.Entity<Category>(entity =>
    {
      entity.HasKey(c => c.CategoryId);

      entity.Property(c => c.CategoryName)
            .IsRequired()
            .HasMaxLength(100);

      entity.HasIndex(c => c.CategoryName)
            .IsUnique();
    });

    // Product Configuration
    modelBuilder.Entity<Product>(entity =>
    {
      entity.HasKey(p => p.ProductId);

      entity.Property(p => p.ProductName)
            .IsRequired()
            .HasMaxLength(150);

      entity.Property(p => p.Description)
            .HasMaxLength(1000);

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

      // Indexes for product search and filtering
      entity.HasIndex(p => p.ProductName);

      entity.HasIndex(p => p.CategoryId);

      entity.HasIndex(p => p.Price);

      entity.HasIndex(p => p.IsActive);
    });

    // Cart Configuration
    modelBuilder.Entity<Cart>(entity =>
    {
      entity.HasKey(c => c.CartId);

      entity.HasOne(c => c.User)
            .WithOne()
            .HasForeignKey<Cart>(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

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

      entity.HasOne(ci => ci.Cart)
            .WithMany(c => c.CartItems)
            .HasForeignKey(ci => ci.CartId)
            .OnDelete(DeleteBehavior.Cascade);

      entity.HasOne(ci => ci.Product)
            .WithMany()
            .HasForeignKey(ci => ci.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

      // Prevent duplicate products in the same cart
      entity.HasIndex(ci => new { ci.CartId, ci.ProductId })
            .IsUnique();
    });
    modelBuilder.Entity<Order>()
    .HasOne(o => o.User)
    .WithMany()
    .HasForeignKey(o => o.UserId)
    .OnDelete(DeleteBehavior.Restrict);
    modelBuilder.Entity<OrderItem>()
    .HasOne(oi => oi.Order)
    .WithMany(o => o.OrderItems)
    .HasForeignKey(oi => oi.OrderId)
    .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<OrderItem>()
        .HasOne(oi => oi.Product)
        .WithMany()
        .HasForeignKey(oi => oi.ProductId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<OrderItem>()
        .Property(oi => oi.UnitPrice)
        .HasPrecision(18, 2);

    modelBuilder.Entity<OrderItem>()
        .Property(oi => oi.Subtotal)
        .HasPrecision(18, 2);

        modelBuilder.Entity<Payment>()
        .HasOne(p => p.Order)
        .WithMany(o => o.Payments)
        .HasForeignKey(p => p.OrderId)
        .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Payment>()
            .Property(p => p.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Payment>()
            .Property(p => p.PaymentMethod)
            .HasMaxLength(50);

        modelBuilder.Entity<Payment>()
            .Property(p => p.PaymentStatus)
            .HasMaxLength(30);

        modelBuilder.Entity<Payment>()
            .Property(p => p.TransactionId)
            .HasMaxLength(100);

        modelBuilder.Entity<Payment>()
            .HasIndex(p => p.TransactionId)
            .IsUnique();
    }
}
