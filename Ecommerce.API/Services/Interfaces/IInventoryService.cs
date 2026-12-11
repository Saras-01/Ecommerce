using Ecommerce.API.DTOs.Inventory;

namespace Ecommerce.API.Services.Interfaces;

public interface IInventoryService
{
    Task<IEnumerable<InventoryResponseDto>> GetAllInventoryAsync();

    Task<InventoryResponseDto?> GetInventoryByIdAsync(int productId);

    Task<InventoryResponseDto?> UpdateStockAsync(
        int productId,
        UpdateStockDto dto);
    Task<InventoryResponseDto?> AdjustStockAsync(
    int productId,
    StockAdjustmentDto dto);
    Task<IEnumerable<StockAlertDto>> GetLowStockProductsAsync(int threshold);
    Task<IEnumerable<StockAlertDto>> GetOutOfStockProductsAsync();
}