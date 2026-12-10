using Ecommerce.API.Models;
using Microsoft.EntityFrameworkCore.Storage;

namespace Ecommerce.API.Repositories.Interfaces;

public interface ICheckoutRepository
{
    Task<IDbContextTransaction> BeginTransactionAsync();

    Task<Cart?> GetCartByUserIdAsync(int userId);

    Task AddOrderAsync(Order order);

    Task AddOrderItemsAsync(List<OrderItem> orderItems);

    Task<bool> ReduceStockAsync(int productId, int quantity);

    Task AddPaymentAsync(Payment payment);

    Task ClearCartAsync(Cart cart);

    Task SaveChangesAsync();
}