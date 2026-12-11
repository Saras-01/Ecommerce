using Ecommerce.API.DTOs.Dashboard.Reports;

namespace Ecommerce.API.Services.Interfaces;

public interface IDashboardReportService
{
    Task<IEnumerable<SalesStatisticsDto>> GetSalesStatisticsAsync();

    Task<IEnumerable<OrderStatusSummaryDto>> GetOrderStatusSummaryAsync();

    Task<IEnumerable<LowStockReportDto>> GetLowStockReportAsync();
}