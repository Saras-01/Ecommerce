using Ecommerce.API.DTOs.Product;
using Ecommerce.API.Models;
using Ecommerce.API.Repositories.Interfaces;
using Ecommerce.API.Services.Interfaces;

namespace Ecommerce.API.Services;

public class ProductService : IProductService
{
  private readonly IProductRepository _productRepository;
  private readonly ICategoryRepository _categoryRepository;

  public ProductService(
      IProductRepository productRepository,
      ICategoryRepository categoryRepository)
  {
    _productRepository = productRepository;
    _categoryRepository = categoryRepository;
  }

  public async Task<ProductResponseDto> CreateProductAsync(
      CreateProductDto productDto)
  {
    var category = await _categoryRepository.GetByIdAsync(
        productDto.CategoryId);

    if (category == null)
      throw new InvalidOperationException("Category does not exist.");

    var product = new Product
    {
      ProductName = productDto.ProductName.Trim(),
      Description = productDto.Description?.Trim(),
      Price = productDto.Price,
      StockQuantity = productDto.StockQuantity,
      CategoryId = productDto.CategoryId,
      IsActive = true,
      Category = category
    };

    var createdProduct =
        await _productRepository.CreateAsync(product);

    return MapToResponseDto(createdProduct);
  }

  public async Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync()
  {
    var products = await _productRepository.GetAllAsync();

    return products.Select(MapToResponseDto);
  }

  // Search, Filtering, Sorting and Pagination
  public async Task<PaginatedProductResponseDto> GetProductsAsync(
      ProductQueryParametersDto parameters)
  {
    if (parameters.MinPrice < 0 || parameters.MaxPrice < 0)
      throw new ArgumentException("Price cannot be negative.");

    if (parameters.MinPrice.HasValue &&
        parameters.MaxPrice.HasValue &&
        parameters.MinPrice > parameters.MaxPrice)
    {
      throw new ArgumentException(
          "Minimum price cannot be greater than maximum price.");
    }

    if (!string.IsNullOrWhiteSpace(parameters.SortBy) &&
        !new[] { "ProductName", "Price" }
            .Contains(parameters.SortBy, StringComparer.OrdinalIgnoreCase))
    {
      throw new ArgumentException(
          "Invalid sorting field. Use ProductName or Price.");
    }

    if (!string.IsNullOrWhiteSpace(parameters.SortOrder) &&
        !new[] { "asc", "desc" }
            .Contains(parameters.SortOrder, StringComparer.OrdinalIgnoreCase))
    {
      throw new ArgumentException(
          "Invalid sorting order. Use asc or desc.");
    }

    var (products, totalRecords) =
        await _productRepository.GetProductsAsync(parameters);

    int pageNumber = Math.Max(1, parameters.PageNumber);
    int pageSize = Math.Clamp(parameters.PageSize, 1, 100);

    var productDtos = products
        .Select(MapToResponseDto)
        .ToList();

    return new PaginatedProductResponseDto
    {
      Products = productDtos,
      TotalRecords = totalRecords,
      PageNumber = pageNumber,
      PageSize = pageSize,
      TotalPages = (int)Math.Ceiling(
            totalRecords / (double)pageSize)
    };
  }

  public async Task<ProductResponseDto?> GetProductByIdAsync(int id)
  {
    var product = await _productRepository.GetByIdAsync(id);

    if (product == null)
      return null;

    return MapToResponseDto(product);
  }

  public async Task<ProductResponseDto?> UpdateProductAsync(
      int id,
      UpdateProductDto productDto)
  {
    var category = await _categoryRepository.GetByIdAsync(
        productDto.CategoryId);

    if (category == null)
      throw new InvalidOperationException("Category does not exist.");

    var product = new Product
    {
      ProductName = productDto.ProductName.Trim(),
      Description = productDto.Description?.Trim(),
      Price = productDto.Price,
      StockQuantity = productDto.StockQuantity,
      CategoryId = productDto.CategoryId,
      IsActive = productDto.IsActive,
      Category = category
    };

    var updatedProduct =
        await _productRepository.UpdateAsync(id, product);

    if (updatedProduct == null)
      return null;

    updatedProduct.Category = category;

    return MapToResponseDto(updatedProduct);
  }

  public async Task<bool> DeleteProductAsync(int id)
  {
    return await _productRepository.DeleteAsync(id);
  }

  private static ProductResponseDto MapToResponseDto(Product product)
  {
    return new ProductResponseDto
    {
      ProductId = product.ProductId,
      ProductName = product.ProductName,
      Description = product.Description,
      Price = product.Price,
      StockQuantity = product.StockQuantity,
      IsActive = product.IsActive,
      CategoryId = product.CategoryId,
      CategoryName = product.Category?.CategoryName
    };
  }
}
