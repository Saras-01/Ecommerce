using Ecommerce.API.Data;
using Ecommerce.API.DTOs.Dashboard;
using Ecommerce.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly ApplicationDbContext _context;

    public DashboardRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
    {
        var totalSales = await _context.Orders
            .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

        var totalOrders = await _context.Orders
            .CountAsync();

        var totalProducts = await _context.Products
            .CountAsync();

        var totalCustomers = await _context.Users
            .CountAsync();

        return new DashboardSummaryDto
        {
            TotalSales = totalSales,
            TotalOrders = totalOrders,
            TotalProducts = totalProducts,
            TotalCustomers = totalCustomers
        };
    }
}