namespace Ecommerce.API.DTOs.Dashboard.Reports;

public class LowStockReportDto
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string? CategoryName { get; set; }

    public int StockQuantity { get; set; }
}