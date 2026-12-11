using Ecommerce.API.DTOs.Dashboard;

namespace Ecommerce.API.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetDashboardSummaryAsync();
}