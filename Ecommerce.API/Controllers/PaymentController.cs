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
    [HttpPost("order/{orderId}")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> ProcessPayment(
        int orderId,
        ProcessPaymentDto dto)
    {
        try
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var payment = await _paymentService.ProcessPaymentAsync(
                orderId,
                userId,
                dto);

            if (payment == null)
                return NotFound(new
                {
                    message = "Order not found."
                });

            return Ok(payment);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    // GET: api/payment/my-payments
    [HttpGet("my-payments")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetMyPayments()
    {
        var userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var payments = await _paymentService.GetMyPaymentsAsync(userId);

        return Ok(payments);
    }

    // GET: api/payment/1
    [HttpGet("{id}")]
    public async Task<IActionResult> GetPaymentById(int id)
    {
        try
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var payment = await _paymentService.GetByIdAsync(id, userId);

            if (payment == null)
                return NotFound(new
                {
                    message = "Payment not found."
                });

            return Ok(payment);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    // GET: api/payment
    // Admin only
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllPayments()
    {
        var payments = await _paymentService.GetAllAsync();

        return Ok(payments);
    }
}