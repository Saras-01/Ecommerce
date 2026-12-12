using Ecommerce.API.DTOs.Order;

namespace Ecommerce.API.Services.Interfaces;

public interface IOrderService
{
    Task<OrderResponseDto?> GetByIdAsync(
    int orderId,
    int? userId = null);

    Task<IEnumerable<OrderResponseDto>> GetAllAsync();

    Task<IEnumerable<OrderResponseDto>> GetByUserIdAsync(int userId);

    Task<OrderResponseDto> CreateAsync(CreateOrderDto dto, int userId);

    Task<bool> UpdateAsync(int orderId, UpdateOrderDto dto);

    Task<bool> DeleteAsync(int orderId);

    Task<bool> CancelOrderAsync(int orderId, int userId);
}