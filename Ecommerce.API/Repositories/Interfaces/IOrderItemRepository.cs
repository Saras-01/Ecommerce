using Ecommerce.API.Models;

namespace Ecommerce.API.Repositories.Interfaces;

public interface IOrderItemRepository
{
  Task<OrderItem?> GetByIdAsync(int orderItemId);

  Task<IEnumerable<OrderItem>> GetAllAsync();

  Task<IEnumerable<OrderItem>> GetByOrderIdAsync(int orderId);

  Task<Order?> GetOrderByIdAsync(int orderId);

  Task<Product?> GetProductByIdAsync(int productId);

  Task AddAsync(OrderItem orderItem);

  void Update(OrderItem orderItem);

  void Delete(OrderItem orderItem);

  Task SaveChangesAsync();
}
