using Ecommerce.API.Data;
using Ecommerce.API.DTOs.Dashboard.Reports;
using Ecommerce.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Repositories;

public class DashboardReportRepository : IDashboardReportRepository
{
    private readonly ApplicationDbContext _context;

    public DashboardReportRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // Sales Statistics using LINQ GroupBy and Sum
    public async Task<IEnumerable<SalesStatisticsDto>> GetSalesStatisticsAsync()
    {
        var sales = await _context.Orders
            .Where(o => o.OrderStatus == "Paid")
            .GroupBy(o => o.OrderDate.Date)
            .Select(g => new SalesStatisticsDto
            {
                Date = g.Key,
                TotalSales = g.Sum(o => o.TotalAmount),
                TotalOrders = g.Count()
            })
            .OrderByDescending(x => x.Date)
            .ToListAsync();

        return sales;
    }

    // Order Status Summary using LINQ GroupBy and Count
    public async Task<IEnumerable<OrderStatusSummaryDto>> GetOrderStatusSummaryAsync()
    {
        var summary = await _context.Orders
            .GroupBy(o => o.OrderStatus)
            .Select(g => new OrderStatusSummaryDto
            {
                OrderStatus = g.Key,
                TotalOrders = g.Count()
            })
            .OrderBy(x => x.OrderStatus)
            .ToListAsync();

        return summary;
    }

    // Low Stock Report using LINQ Where
    public async Task<IEnumerable<LowStockReportDto>> GetLowStockReportAsync()
    {
        var products = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.StockQuantity > 0 &&
                        p.StockQuantity <= 10)
            .Select(p => new LowStockReportDto
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                CategoryName = p.Category != null
                    ? p.Category.CategoryName
                    : null,
                StockQuantity = p.StockQuantity
            })
            .OrderBy(p => p.StockQuantity)
            .ToListAsync();

        return products;
    }
}