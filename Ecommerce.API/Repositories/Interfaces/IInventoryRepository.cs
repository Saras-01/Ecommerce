using Ecommerce.API.Models;

namespace Ecommerce.API.Repositories.Interfaces;

public interface IInventoryRepository
{
    Task<IEnumerable<Product>> GetAllInventoryAsync();

    Task<Product?> GetInventoryByIdAsync(int productId);

    Task<Product?> UpdateStockAsync(
        int productId,
        int stockQuantity);
    Task<Product?> AdjustStockAsync(
    int productId,
    int adjustmentQuantity);
    Task<IEnumerable<Product>> GetLowStockProductsAsync(int threshold);
    Task<IEnumerable<Product>> GetOutOfStockProductsAsync();
}