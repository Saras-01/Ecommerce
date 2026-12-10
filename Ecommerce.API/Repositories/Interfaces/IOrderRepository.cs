using Ecommerce.API.Models;

namespace Ecommerce.API.Repositories.Interfaces;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int orderId);

    Task<IEnumerable<Order>> GetAllAsync();

    Task<IEnumerable<Order>> GetByUserIdAsync(int userId);

    Task AddAsync(Order order);

    void Update(Order order);

    void Delete(Order order);

    Task SaveChangesAsync();
}