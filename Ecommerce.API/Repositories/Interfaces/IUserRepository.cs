using Ecommerce.API.Models;

namespace Ecommerce.API.Repositories.Interfaces;

public interface IUserRepository
{
  Task<User?> GetByEmailAsync(string email);

  Task<User> CreateAsync(User user);

  // Get all customers waiting for admin approval
  Task<List<User>> GetPendingCustomersAsync();

  // Get a customer by their ID
  Task<User?> GetByIdAsync(int userId);

  // Update customer details after approval
  Task UpdateAsync(User user);
}
