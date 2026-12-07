using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.DTOs.Product;

public class UpdateProductDto
{
  [Required(ErrorMessage = "Product name is required")]
  [StringLength(150, MinimumLength = 2)]
  public string ProductName { get; set; } = string.Empty;

  [StringLength(500)]
  public string? Description { get; set; }

  [Range(0.01, 10000000)]
  public decimal Price { get; set; }

  [Range(0, int.MaxValue)]
  public int StockQuantity { get; set; }

  [Required]
  [Range(1, int.MaxValue)]
  public int CategoryId { get; set; }

  public bool IsActive { get; set; }
}
