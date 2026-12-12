using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.DTOs.Inventory;

public class UpdateStockDto
{
    [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative.")]
    public int StockQuantity { get; set; }
}