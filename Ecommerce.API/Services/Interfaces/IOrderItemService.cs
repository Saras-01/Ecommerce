using Ecommerce.API.DTOs.OrderItem;

namespace Ecommerce.API.Services.Interfaces;

public interface IOrderItemService
{
  Task<OrderItemResponseDto?> GetByIdAsync(int orderItemId);

  Task<IEnumerable<OrderItemResponseDto>> GetAllAsync();

  Task<IEnumerable<OrderItemResponseDto>> GetByOrderIdAsync(int orderId);

  Task<OrderItemResponseDto?> CreateAsync(CreateOrderItemDto dto);

  Task<bool> UpdateAsync(int orderItemId, UpdateOrderItemDto dto);

  Task<bool> DeleteAsync(int orderItemId);
}
