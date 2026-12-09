using Ecommerce.API.Models;

namespace Ecommerce.API.Repositories.Interfaces;

public interface IUserRepository
{
  Task<User?> GetByEmailAsync(string email);

  Task<User> CreateAsync(User user);

  Task<List<User>> GetPendingCustomersAsync();

  Task<List<User>> GetAllCustomersAsync();

  Task<User?> GetByIdAsync(int userId);

  Task UpdateAsync(User user);
}
