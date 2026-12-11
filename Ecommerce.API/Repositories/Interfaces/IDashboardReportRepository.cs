using Ecommerce.API.DTOs.Dashboard.Reports;

namespace Ecommerce.API.Repositories.Interfaces;

public interface IDashboardReportRepository
{
    Task<IEnumerable<SalesStatisticsDto>> GetSalesStatisticsAsync();

    Task<IEnumerable<OrderStatusSummaryDto>> GetOrderStatusSummaryAsync();

    Task<IEnumerable<LowStockReportDto>> GetLowStockReportAsync();
}