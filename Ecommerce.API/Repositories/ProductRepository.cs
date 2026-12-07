using Ecommerce.API.Data;
using Ecommerce.API.Models;
using Ecommerce.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Repositories;

public class ProductRepository : IProductRepository
{
  private readonly ApplicationDbContext _context;

  public ProductRepository(ApplicationDbContext context)
  {
    _context = context;
  }

  public async Task<Product> CreateAsync(Product product)
  {
    await _context.Products.AddAsync(product);
    await _context.SaveChangesAsync();

    return product;
  }

  public async Task<IEnumerable<Product>> GetAllAsync()
  {
    return await _context.Products
        .Include(p => p.Category)
        .ToListAsync();
  }

  public async Task<Product?> GetByIdAsync(int id)
  {
    return await _context.Products
        .Include(p => p.Category)
        .FirstOrDefaultAsync(p => p.ProductId == id);
  }

  public async Task<Product?> UpdateAsync(int id, Product product)
  {
    var existingProduct = await _context.Products.FindAsync(id);

    if (existingProduct == null)
      return null;

    existingProduct.ProductName = product.ProductName;
    existingProduct.Description = product.Description;
    existingProduct.Price = product.Price;
    existingProduct.StockQuantity = product.StockQuantity;
    existingProduct.IsActive = product.IsActive;
    existingProduct.CategoryId = product.CategoryId;

    await _context.SaveChangesAsync();

    return existingProduct;
  }

  public async Task<bool> DeleteAsync(int id)
  {
    var product = await _context.Products.FindAsync(id);

    if (product == null)
      return false;

    _context.Products.Remove(product);
    await _context.SaveChangesAsync();

    return true;
  }
}
