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

  public async Task<OrderResponseDto?> GetByIdAsync(int orderId)
  {
    var order = await _orderRepository.GetByIdAsync(orderId);

    if (order == null)
      return null;

    return MapToDto(order);
  }

  public async Task<IEnumerable<OrderResponseDto>> GetAllAsync()
  {
    var orders = await _orderRepository.GetAllAsync();

    return orders.Select(MapToDto);
  }

  public async Task<IEnumerable<OrderResponseDto>> GetByUserIdAsync(int userId)
  {
    var orders = await _orderRepository.GetByUserIdAsync(userId);

    return orders.Select(MapToDto);
  }

  public async Task<OrderResponseDto> CreateAsync(
      CreateOrderDto dto, int userId)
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

  public async Task<bool> UpdateAsync(
      int orderId, UpdateOrderDto dto)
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

  public async Task<bool> DeleteAsync(int orderId)
  {
    var order = await _orderRepository.GetByIdAsync(orderId);

    if (order == null)
      return false;

    _orderRepository.Delete(order);
    await _orderRepository.SaveChangesAsync();

    return true;
  }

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
