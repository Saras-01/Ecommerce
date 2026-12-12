using Ecommerce.API.DTOs.Order;
using Ecommerce.API.Models;
using Ecommerce.API.Repositories.Interfaces;
using Ecommerce.API.Services.Interfaces;

namespace Ecommerce.API.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;

    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    // Get order by ID with customer ownership validation
    public async Task<OrderResponseDto?> GetByIdAsync(
        int orderId,
        int? userId = null)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);

        if (order == null)
            return null;

        // Customers can access only their own orders
        if (userId.HasValue && order.UserId != userId.Value)
            return null;

        return MapToDto(order);
    }

    // Admin: Get all orders
    public async Task<IEnumerable<OrderResponseDto>> GetAllAsync()
    {
        var orders = await _orderRepository.GetAllAsync();

        return orders.Select(MapToDto);
    }

    // Customer: Get their own orders
    public async Task<IEnumerable<OrderResponseDto>> GetByUserIdAsync(
        int userId)
    {
        var orders = await _orderRepository.GetByUserIdAsync(userId);

        return orders.Select(MapToDto);
    }

    // Create order
    public async Task<OrderResponseDto> CreateAsync(
        CreateOrderDto dto,
        int userId)
    {
        var order = new Order
        {
            UserId = userId,
            OrderDate = DateTime.UtcNow,
            TotalAmount = dto.TotalAmount,
            OrderStatus = "Pending",
            DeliveryAddress = dto.DeliveryAddress
        };

        await _orderRepository.AddAsync(order);
        await _orderRepository.SaveChangesAsync();

        return MapToDto(order);
    }

    // Admin: Update order
    public async Task<bool> UpdateAsync(
        int orderId,
        UpdateOrderDto dto)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);

        if (order == null)
            return false;

        order.OrderStatus = dto.OrderStatus;
        order.DeliveryAddress = dto.DeliveryAddress;

        _orderRepository.Update(order);
        await _orderRepository.SaveChangesAsync();

        return true;
    }

    // Admin: Delete order
    public async Task<bool> DeleteAsync(int orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);

        if (order == null)
            return false;

        _orderRepository.Delete(order);
        await _orderRepository.SaveChangesAsync();

        return true;
    }

    // Customer: Cancel their own order
    public async Task<bool> CancelOrderAsync(
        int orderId,
        int userId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);

        if (order == null)
            return false;

        // Verify customer ownership
        if (order.UserId != userId)
            return false;

        // Only Pending and Paid orders can be cancelled
        var eligibleStatuses = new[]
        {
            "Pending",
            "Paid"
        };

        if (!eligibleStatuses.Contains(
            order.OrderStatus,
            StringComparer.OrdinalIgnoreCase))
        {
            return false;
        }

        // Restore product stock
        foreach (var item in order.OrderItems)
        {
            if (item.Product != null)
            {
                item.Product.StockQuantity += item.Quantity;
            }
        }

        // Update order status
        order.OrderStatus = "Cancelled";

        // Update payment status
        foreach (var payment in order.Payments)
        {
            payment.PaymentStatus = "Cancelled";
        }

        _orderRepository.Update(order);
        await _orderRepository.SaveChangesAsync();

        return true;
    }

    // Map entity to response DTO
    private static OrderResponseDto MapToDto(Order order)
    {
        return new OrderResponseDto
        {
            OrderId = order.OrderId,
            UserId = order.UserId,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            OrderStatus = order.OrderStatus,
            DeliveryAddress = order.DeliveryAddress
        };
    }
}