using Ecommerce.API.Models;
using Ecommerce.API.Repositories.Interfaces;
using Ecommerce.API.Services.Interfaces;

namespace Ecommerce.API.Services;

public class CustomerApprovalService : ICustomerApprovalService
{
  private readonly IUserRepository _userRepository;

  public CustomerApprovalService(IUserRepository userRepository)
  {
    _userRepository = userRepository;
  }

  // Get customers waiting for approval
  public async Task<List<User>> GetPendingCustomersAsync()
  {
    return await _userRepository.GetPendingCustomersAsync();
  }

  // Get all registered customers
  public async Task<List<User>> GetAllCustomersAsync()
  {
    return await _userRepository.GetAllCustomersAsync();
  }

  // Approve a customer
  public async Task ApproveCustomerAsync(int userId)
  {
    var user = await _userRepository.GetByIdAsync(userId);

    if (user is null)
    {
      throw new KeyNotFoundException("Customer not found.");
    }

    if (user.Role != "Customer")
    {
      throw new InvalidOperationException(
          "Only customer accounts can be approved.");
    }

    if (user.IsApproved)
    {
      throw new InvalidOperationException(
          "This customer is already approved.");
    }

    user.IsApproved = true;

    await _userRepository.UpdateAsync(user);
  }
}
