using Ecommerce.API.Data;
using Ecommerce.API.Models;
using Ecommerce.API.DTOs.Product;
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

  // Search, Filtering, Sorting and Pagination
  public async Task<(IEnumerable<Product> Products, int TotalRecords)>
      GetProductsAsync(ProductQueryParametersDto parameters)
  {
    // Start with the Products table
    IQueryable<Product> query = _context.Products
        .Include(p => p.Category)
        .AsNoTracking()
        .Where(p => p.IsActive);

    // 1. Search by product name
    if (!string.IsNullOrWhiteSpace(parameters.Search))
    {
      string search = parameters.Search.Trim();

      query = query.Where(p =>
          p.ProductName.Contains(search));
    }

    // 2. Filter by category
    if (parameters.CategoryId.HasValue)
    {
      query = query.Where(p =>
          p.CategoryId == parameters.CategoryId.Value);
    }

    // 3. Filter by minimum price
    if (parameters.MinPrice.HasValue)
    {
      query = query.Where(p =>
          p.Price >= parameters.MinPrice.Value);
    }

    // 4. Filter by maximum price
    if (parameters.MaxPrice.HasValue)
    {
      query = query.Where(p =>
          p.Price <= parameters.MaxPrice.Value);
    }

    // Count matching records before pagination
    int totalRecords = await query.CountAsync();

    // 5. Sorting
    query = parameters.SortBy.Trim().ToLower() switch
    {
      "price" => parameters.SortOrder.ToLower() == "desc"
          ? query.OrderByDescending(p => p.Price)
          : query.OrderBy(p => p.Price),

      "productname" => parameters.SortOrder.ToLower() == "desc"
          ? query.OrderByDescending(p => p.ProductName)
          : query.OrderBy(p => p.ProductName),

      _ => query.OrderBy(p => p.ProductId)
    };

    // 6. Pagination
    int pageNumber = Math.Max(1, parameters.PageNumber);
    int pageSize = Math.Clamp(parameters.PageSize, 1, 100);

    var products = await query
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    return (products, totalRecords);
  }
}
