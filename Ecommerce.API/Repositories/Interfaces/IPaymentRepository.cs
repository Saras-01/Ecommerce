using Ecommerce.API.Models;

namespace Ecommerce.API.Repositories.Interfaces;

public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(int paymentId);

    Task<IEnumerable<Payment>> GetAllAsync();

    Task<IEnumerable<Payment>> GetByUserIdAsync(int userId);

    Task<Order?> GetOrderByIdAsync(int orderId);

    Task<bool> HasSuccessfulPaymentAsync(int orderId);

    Task AddAsync(Payment payment);

    Task SaveChangesAsync();
}