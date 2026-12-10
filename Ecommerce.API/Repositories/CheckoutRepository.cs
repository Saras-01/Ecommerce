using Ecommerce.API.Data;
using Ecommerce.API.Models;
using Ecommerce.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;

namespace Ecommerce.API.Repositories;

public class CheckoutRepository : ICheckoutRepository
{
    private readonly ApplicationDbContext _context;

    public CheckoutRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // Begin database transaction
    public async Task<IDbContextTransaction> BeginTransactionAsync()
    {
        return await _context.Database.BeginTransactionAsync(
            IsolationLevel.Serializable);
    }

    // Retrieve customer cart with cart items and products
    public async Task<Cart?> GetCartByUserIdAsync(int userId)
    {
        return await _context.Carts
            .Include(c => c.CartItems)
            .ThenInclude(ci => ci.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);
    }

    // Add new order
    public async Task AddOrderAsync(Order order)
    {
        await _context.Orders.AddAsync(order);
    }

    // Add order items
    public async Task AddOrderItemsAsync(List<OrderItem> orderItems)
    {
        await _context.OrderItems.AddRangeAsync(orderItems);
    }

    // Reduce product stock
    public async Task<bool> ReduceStockAsync(
        int productId,
        int quantity)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p =>
                p.ProductId == productId &&
                p.IsActive);

        if (product == null)
        {
            return false;
        }

        if (quantity <= 0 || product.StockQuantity < quantity)
        {
            return false;
        }

        product.StockQuantity -= quantity;

        return true;
    }

    // Add payment record
    public async Task AddPaymentAsync(Payment payment)
    {
        await _context.Payments.AddAsync(payment);
    }

    // Remove purchased cart items
    public async Task ClearCartAsync(Cart cart)
    {
        _context.CartItems.RemoveRange(cart.CartItems);
    }

    // Save changes
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}