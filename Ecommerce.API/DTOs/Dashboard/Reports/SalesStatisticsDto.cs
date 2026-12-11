namespace Ecommerce.API.DTOs.Dashboard.Reports;

public class SalesStatisticsDto
{
    public DateTime Date { get; set; }

    public decimal TotalSales { get; set; }

    public int TotalOrders { get; set; }
}