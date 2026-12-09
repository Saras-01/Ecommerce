using Ecommerce.API.Models;
using Ecommerce.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Data;

public static class DbSeeder
{
  public static async Task SeedAsync(
      IServiceProvider services,
      IConfiguration configuration)
  {
    using var scope = services.CreateScope();

    var db = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    // Apply pending EF Core migrations
    await db.Database.MigrateAsync();

    // Check whether an Admin already exists
    bool adminExists = await db.Users
        .AnyAsync(u => u.Role == "Admin");

    if (adminExists)
    {
      Console.WriteLine("ShopEase Admin account already exists.");
      return;
    }

    // Read Admin credentials from User Secrets
    var seed = configuration.GetSection("SeedUsers");

    var name = seed["AdminName"];
    var email = seed["AdminEmail"];
    var password = seed["AdminPassword"];

    // Validate configuration
    if (string.IsNullOrWhiteSpace(name) ||
        string.IsNullOrWhiteSpace(email) ||
        string.IsNullOrWhiteSpace(password))
    {
      throw new InvalidOperationException(
          "Admin configuration is missing. " +
          "Configure SeedUsers:AdminName, " +
          "SeedUsers:AdminEmail and SeedUsers:AdminPassword " +
          "using .NET User Secrets.");
    }

    email = email.Trim().ToLowerInvariant();

    // Check whether the email is already registered
    bool emailExists = await db.Users
        .AnyAsync(u => u.Email == email);

    if (emailExists)
    {
      throw new InvalidOperationException(
          "The configured Admin email already belongs to another account.");
    }

    if (password.Length < 8)
    {
      throw new InvalidOperationException(
          "Admin password must contain at least 8 characters.");
    }

    var hasher = scope.ServiceProvider
        .GetRequiredService<IPasswordHasher>();

    // Create Admin account
    var admin = new User
    {
      Name = name.Trim(),
      Email = email,
      PasswordHash = hasher.Hash(password),
      Role = "Admin",
      IsActive = true,
      IsApproved = true
    };

    db.Users.Add(admin);

    await db.SaveChangesAsync();

    Console.WriteLine("ShopEase Admin account created successfully.");
    Console.WriteLine($"Admin Email: {email}");
    Console.WriteLine("Role: Admin");
  }
}
