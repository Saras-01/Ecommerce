using Ecommerce.API.Models;

namespace Ecommerce.API.Repositories.Interfaces;

public interface IProductRepository
{
  Task<Product> CreateAsync(Product product);

  Task<IEnumerable<Product>> GetAllAsync();

  Task<Product?> GetByIdAsync(int id);

  Task<Product?> UpdateAsync(int id, Product product);

  Task<bool> DeleteAsync(int id);
}
