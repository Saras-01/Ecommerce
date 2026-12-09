using Ecommerce.API.DTOs.Product;

namespace Ecommerce.API.Services.Interfaces;

public interface IProductService
{
  Task<ProductResponseDto> CreateProductAsync(CreateProductDto productDto);

  Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync();

  Task<PaginatedProductResponseDto> GetProductsAsync(
      ProductQueryParametersDto parameters);

  Task<ProductResponseDto?> GetProductByIdAsync(int id);

  Task<ProductResponseDto?> UpdateProductAsync(
      int id, UpdateProductDto productDto);

  Task<bool> DeleteProductAsync(int id);
}
