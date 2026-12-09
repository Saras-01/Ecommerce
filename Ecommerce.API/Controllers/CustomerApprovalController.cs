using Ecommerce.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class CustomerApprovalController : ControllerBase
{
  private readonly ICustomerApprovalService _approvalService;

  public CustomerApprovalController(
      ICustomerApprovalService approvalService)
  {
    _approvalService = approvalService;
  }

  // GET: api/CustomerApproval/pending
  [HttpGet("pending")]
  public async Task<IActionResult> GetPendingCustomers()
  {
    var customers =
        await _approvalService.GetPendingCustomersAsync();

    var result = customers.Select(customer => new
    {
      customer.UserId,
      customer.Name,
      customer.Email,
      customer.IsApproved,
      customer.IsActive
    });

    return Ok(result);
  }

  // GET: api/CustomerApproval/all
  [HttpGet("all")]
  public async Task<IActionResult> GetAllCustomers()
  {
    var customers =
        await _approvalService.GetAllCustomersAsync();

    var result = customers.Select(customer => new
    {
      customer.UserId,
      customer.Name,
      customer.Email,
      customer.IsApproved,
      customer.IsActive
    });

    return Ok(result);
  }

  // PUT: api/CustomerApproval/approve/5
  [HttpPut("approve/{userId:int}")]
  public async Task<IActionResult> ApproveCustomer(int userId)
  {
    try
    {
      await _approvalService.ApproveCustomerAsync(userId);

      return Ok(new
      {
        message = "Customer approved successfully."
      });
    }
    catch (KeyNotFoundException ex)
    {
      return NotFound(new { message = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
      return BadRequest(new { message = ex.Message });
    }
  }
}
