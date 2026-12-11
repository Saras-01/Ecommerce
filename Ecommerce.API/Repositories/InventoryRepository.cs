using Ecommerce.API.Data;
using Ecommerce.API.Models;
using Ecommerce.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Repositories;

public class InventoryRepository : IInventoryRepository
{
    private readonly ApplicationDbContext _context;

    public InventoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetAllInventoryAsync()
    {
        return await _context.Products
            .Include(p => p.Category)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Product?> GetInventoryByIdAsync(int productId)
    {
        return await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductId == productId);
    }

    public async Task<Product?> UpdateStockAsync(
        int productId,
        int stockQuantity)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.ProductId == productId);

        if (product == null)
            return null;

        product.StockQuantity = stockQuantity;

        await _context.SaveChangesAsync();

        return product;
    }

    public async Task<Product?> AdjustStockAsync(
    int productId,
    int adjustmentQuantity)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.ProductId == productId);

        if (product == null)
            return null;

        product.StockQuantity += adjustmentQuantity;

        await _context.SaveChangesAsync();

        return product;
    }
    public async Task<IEnumerable<Product>> GetLowStockProductsAsync(int threshold)
    {
        return await _context.Products
            .Include(p => p.Category)
            .Where(p => p.StockQuantity > 0 &&
                        p.StockQuantity <= threshold)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetOutOfStockProductsAsync()
    {
        return await _context.Products
            .Include(p => p.Category)
            .Where(p => p.StockQuantity == 0)
            .AsNoTracking()
            .ToListAsync();
    }
}