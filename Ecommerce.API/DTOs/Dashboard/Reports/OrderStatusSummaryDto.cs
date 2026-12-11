namespace Ecommerce.API.DTOs.Dashboard.Reports;

public class OrderStatusSummaryDto
{
    public string OrderStatus { get; set; } = string.Empty;

    public int TotalOrders { get; set; }
}