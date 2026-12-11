using Ecommerce.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class DashboardReportsController : ControllerBase
{
    private readonly IDashboardReportService _reportService;

    public DashboardReportsController(
        IDashboardReportService reportService)
    {
        _reportService = reportService;
    }

    // GET: api/dashboardreports/sales-statistics
    [HttpGet("sales-statistics")]
    public async Task<IActionResult> GetSalesStatistics()
    {
        var result = await _reportService.GetSalesStatisticsAsync();

        return Ok(result);
    }

    // GET: api/dashboardreports/order-status-summary
    [HttpGet("order-status-summary")]
    public async Task<IActionResult> GetOrderStatusSummary()
    {
        var result = await _reportService.GetOrderStatusSummaryAsync();

        return Ok(result);
    }

    // GET: api/dashboardreports/low-stock-report
    [HttpGet("low-stock-report")]
    public async Task<IActionResult> GetLowStockReport()
    {
        var result = await _reportService.GetLowStockReportAsync();

        return Ok(result);
    }
}