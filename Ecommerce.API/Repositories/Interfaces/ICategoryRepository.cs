using Ecommerce.API.Models;

namespace Ecommerce.API.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        Task<Category> CreateAsync(Category category);

        Task<IEnumerable<Category>> GetAllAsync();

        Task<Category?> GetByIdAsync(int id);

        Task<Category?> UpdateAsync(int id, Category category);

        Task<bool> DeleteAsync(int id);
    }
}