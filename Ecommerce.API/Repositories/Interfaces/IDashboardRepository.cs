using Ecommerce.API.DTOs.Dashboard;

namespace Ecommerce.API.Repositories.Interfaces;

public interface IDashboardRepository
{
    Task<DashboardSummaryDto> GetDashboardSummaryAsync();
}