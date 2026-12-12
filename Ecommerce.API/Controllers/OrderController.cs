using Ecommerce.API.DTOs.Order;
using Ecommerce.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Ecommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    // GET: api/order
    // Admin can view all orders
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllOrders()
    {
        var orders = await _orderService.GetAllAsync();

        return Ok(orders);
    }

    // GET: api/order/{id}
    // Admin can view any order; Customer can view only their own order
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOrderById(int id)
    {
        var isAdmin = User.IsInRole("Admin");

        var userId = isAdmin ? null : GetCurrentUserId();

        if (!isAdmin && userId == null)
            return Unauthorized();

        var order = await _orderService.GetByIdAsync(
            id,
            userId);

        if (order == null)
            return NotFound(new
            {
                message = "Order not found."
            });

        return Ok(order);
    }

    // GET: api/order/my-orders
    // Customer can view their own order history
    [HttpGet("my-orders")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetMyOrders()
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var orders = await _orderService.GetByUserIdAsync(
            userId.Value);

        return Ok(orders);
    }

    // POST: api/order
    // Customer can create an order
    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> CreateOrder(
        CreateOrderDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.DeliveryAddress))
        {
            return BadRequest(new
            {
                message = "Delivery address is required."
            });
        }

        if (dto.TotalAmount <= 0)
        {
            return BadRequest(new
            {
                message = "Total amount must be greater than zero."
            });
        }

        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var order = await _orderService.CreateAsync(
            dto,
            userId.Value);

        return CreatedAtAction(
            nameof(GetOrderById),
            new { id = order.OrderId },
            order);
    }

    // PUT: api/order/{id}
    // Admin can update order
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateOrder(
        int id,
        UpdateOrderDto dto)
    {
        var updated = await _orderService.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound(new
            {
                message = "Order not found."
            });
        }

        return Ok(new
        {
            message = "Order updated successfully."
        });
    }

    // PUT: api/order/cancel/{id}
    // Customer can cancel their own order
    [HttpPut("cancel/{id:int}")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> CancelOrder(int id)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var cancelled = await _orderService.CancelOrderAsync(
            id,
            userId.Value);

        if (!cancelled)
        {
            return BadRequest(new
            {
                message = "Order cannot be cancelled or order not found."
            });
        }

        return Ok(new
        {
            message = "Order cancelled successfully."
        });
    }

    // DELETE: api/order/{id}
    // Admin only
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        var deleted = await _orderService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound(new
            {
                message = "Order not found."
            });
        }

        return Ok(new
        {
            message = "Order deleted successfully."
        });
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