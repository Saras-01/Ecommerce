namespace Ecommerce.API.DTOs.Product;

public class ProductQueryParametersDto
{
  // Search
  public string? Search { get; set; }

  // Filter
  public int? CategoryId { get; set; }

  public decimal? MinPrice { get; set; }

  public decimal? MaxPrice { get; set; }

  // Sorting
  public string SortBy { get; set; } = "ProductName";

  public string SortOrder { get; set; } = "asc";

  // Pagination
  public int PageNumber { get; set; } = 1;

  public int PageSize { get; set; } = 10;
}
