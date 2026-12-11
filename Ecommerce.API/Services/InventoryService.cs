using Ecommerce.API.DTOs.Inventory;
using Ecommerce.API.Repositories.Interfaces;
using Ecommerce.API.Services.Interfaces;

namespace Ecommerce.API.Services;

public class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _inventoryRepository;

    public InventoryService(IInventoryRepository inventoryRepository)
    {
        _inventoryRepository = inventoryRepository;
    }

    public async Task<IEnumerable<InventoryResponseDto>>
        GetAllInventoryAsync()
    {
        var products =
            await _inventoryRepository.GetAllInventoryAsync();

        return products.Select(p => new InventoryResponseDto
        {
            ProductId = p.ProductId,
            ProductName = p.ProductName,
            CategoryName = p.Category?.CategoryName,
            StockQuantity = p.StockQuantity,
            IsActive = p.IsActive
        });
    }

    public async Task<InventoryResponseDto?>
        GetInventoryByIdAsync(int productId)
    {
        var product =
            await _inventoryRepository.GetInventoryByIdAsync(productId);

        if (product == null)
            return null;

        return new InventoryResponseDto
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            CategoryName = product.Category?.CategoryName,
            StockQuantity = product.StockQuantity,
            IsActive = product.IsActive
        };
    }

    public async Task<InventoryResponseDto?> UpdateStockAsync(
        int productId,
        UpdateStockDto dto)
    {
        if (dto.StockQuantity < 0)
            throw new ArgumentException(
                "Stock quantity cannot be negative.");

        var product = await _inventoryRepository.UpdateStockAsync(
            productId,
            dto.StockQuantity);

        if (product == null)
            return null;

        return new InventoryResponseDto
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            StockQuantity = product.StockQuantity,
            IsActive = product.IsActive
        };
    }
    public async Task<InventoryResponseDto?> AdjustStockAsync(
    int productId,
    StockAdjustmentDto dto)
    {
        if (dto.AdjustmentQuantity == 0)
        {
            throw new ArgumentException(
                "Adjustment quantity cannot be zero.");
        }

        var product = await _inventoryRepository
            .GetInventoryByIdAsync(productId);

        if (product == null)
            return null;

        int updatedStock =
            product.StockQuantity + dto.AdjustmentQuantity;

        if (updatedStock < 0)
        {
            throw new InvalidOperationException(
                "Insufficient stock. Stock cannot become negative.");
        }

        var updatedProduct = await _inventoryRepository
            .AdjustStockAsync(
                productId,
                dto.AdjustmentQuantity);

        if (updatedProduct == null)
            return null;

        return new InventoryResponseDto
        {
            ProductId = updatedProduct.ProductId,
            ProductName = updatedProduct.ProductName,
            CategoryName = updatedProduct.Category?.CategoryName,
            StockQuantity = updatedProduct.StockQuantity,
            IsActive = updatedProduct.IsActive
        };
    }
    public async Task<IEnumerable<StockAlertDto>> GetLowStockProductsAsync(int threshold)
    {
        if (threshold <= 0)
            throw new ArgumentException("Threshold must be greater than zero.");

        var products = await _inventoryRepository.GetLowStockProductsAsync(threshold);

        return products.Select(p => new StockAlertDto
        {
            ProductId = p.ProductId,
            ProductName = p.ProductName,
            CategoryName = p.Category?.CategoryName,
            StockQuantity = p.StockQuantity
        });
    }

    public async Task<IEnumerable<StockAlertDto>> GetOutOfStockProductsAsync()
    {
        var products = await _inventoryRepository.GetOutOfStockProductsAsync();

        return products.Select(p => new StockAlertDto
        {
            ProductId = p.ProductId,
            ProductName = p.ProductName,
            CategoryName = p.Category?.CategoryName,
            StockQuantity = p.StockQuantity
        });
    }
}