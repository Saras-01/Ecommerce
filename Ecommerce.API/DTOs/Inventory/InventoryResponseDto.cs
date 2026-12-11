namespace Ecommerce.API.DTOs.Inventory;

public class InventoryResponseDto
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string? CategoryName { get; set; }

    public int StockQuantity { get; set; }

    public bool IsActive { get; set; }
}