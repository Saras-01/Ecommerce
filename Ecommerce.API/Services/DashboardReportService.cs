using Ecommerce.API.DTOs.Dashboard.Reports;
using Ecommerce.API.Repositories.Interfaces;
using Ecommerce.API.Services.Interfaces;

namespace Ecommerce.API.Services;

public class DashboardReportService : IDashboardReportService
{
    private readonly IDashboardReportRepository _repository;

    public DashboardReportService(
        IDashboardReportRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<SalesStatisticsDto>> GetSalesStatisticsAsync()
    {
        return await _repository.GetSalesStatisticsAsync();
    }

    public async Task<IEnumerable<OrderStatusSummaryDto>> GetOrderStatusSummaryAsync()
    {
        return await _repository.GetOrderStatusSummaryAsync();
    }

    public async Task<IEnumerable<LowStockReportDto>> GetLowStockReportAsync()
    {
        return await _repository.GetLowStockReportAsync();
    }
}