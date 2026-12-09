using Ecommerce.API.Models;

namespace Ecommerce.API.Services.Interfaces;

public interface ICustomerApprovalService
{
  Task<List<User>> GetPendingCustomersAsync();

  Task ApproveCustomerAsync(int userId);
}
