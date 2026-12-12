using Ecommerce.API.DTOs.Payment;
using Ecommerce.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Ecommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PaymentController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    // POST: api/payment/order/1
    // Customer can process payment for their own order
    [HttpPost("order/{orderId:int}")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> ProcessPayment(
        int orderId,
        ProcessPaymentDto dto)
    {
        try
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized();

            var payment = await _paymentService.ProcessPaymentAsync(
                orderId,
                userId.Value,
                dto);

            if (payment == null)
            {
                return NotFound(new
                {
                    message = "Order not found."
                });
            }

            return Ok(payment);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    // GET: api/payment/my-payments
    // Customer can view only their own payment history
    [HttpGet("my-payments")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetMyPayments()
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var payments = await _paymentService.GetMyPaymentsAsync(
            userId.Value);

        return Ok(payments);
    }

    // GET: api/payment/1
    // Customer can view only their own payment
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetPaymentById(int id)
    {
        try
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized();

            var payment = await _paymentService.GetByIdAsync(
                id,
                userId.Value);

            if (payment == null)
            {
                return NotFound(new
                {
                    message = "Payment not found."
                });
            }

            return Ok(payment);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    // GET: api/payment
    // Admin can view all payments
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllPayments()
    {
        var payments = await _paymentService.GetAllAsync();

        return Ok(payments);
    }

    // Retrieve authenticated user ID from JWT claims
    private int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (int.TryParse(userIdClaim, out var userId))
            return userId;

        return null;
    }
}