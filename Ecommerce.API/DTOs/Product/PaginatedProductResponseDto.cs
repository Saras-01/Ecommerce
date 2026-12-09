using Ecommerce.API.DTOs.Product;

namespace Ecommerce.API.DTOs.Product;

public class PaginatedProductResponseDto
{
  public IEnumerable<ProductResponseDto> Products { get; set; }
      = new List<ProductResponseDto>();

  public int TotalRecords { get; set; }

  public int PageNumber { get; set; }

  public int PageSize { get; set; }

  public int TotalPages { get; set; }

  public bool HasPreviousPage => PageNumber > 1;

  public bool HasNextPage => PageNumber < TotalPages;
}
