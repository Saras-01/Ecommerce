using Ecommerce.API.Data;
using Ecommerce.API.Models;
using Ecommerce.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Repositories;

public class UserRepository : IUserRepository
{
  private readonly ApplicationDbContext _context;

  public UserRepository(ApplicationDbContext context)
  {
    _context = context;
  }

  public async Task<User?> GetByEmailAsync(string email)
  {
    return await _context.Users
        .FirstOrDefaultAsync(u => u.Email == email);
  }

  public async Task<User> CreateAsync(User user)
  {
    await _context.Users.AddAsync(user);
    await _context.SaveChangesAsync();

    return user;
  }

  // Get customers waiting for approval
  public async Task<List<User>> GetPendingCustomersAsync()
  {
    return await _context.Users
        .Where(u => u.Role == "Customer" && !u.IsApproved)
        .ToListAsync();
  }

  // Get all registered customers
  public async Task<List<User>> GetAllCustomersAsync()
  {
    return await _context.Users
        .Where(u => u.Role == "Customer")
        .OrderBy(u => u.Name)
        .ToListAsync();
  }

  // Get customer by ID
  public async Task<User?> GetByIdAsync(int userId)
  {
    return await _context.Users
        .FirstOrDefaultAsync(u => u.UserId == userId);
  }

  // Update customer information
  public async Task UpdateAsync(User user)
  {
    _context.Users.Update(user);
    await _context.SaveChangesAsync();
  }
}
