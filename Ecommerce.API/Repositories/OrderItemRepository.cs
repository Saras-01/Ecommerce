using Ecommerce.API.Data;
using Ecommerce.API.Models;
using Ecommerce.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Repositories;

public class OrderItemRepository : IOrderItemRepository
{
  private readonly ApplicationDbContext _context;

  public OrderItemRepository(ApplicationDbContext context)
  {
    _context = context;
  }

  public async Task<OrderItem?> GetByIdAsync(int orderItemId)
  {
    return await _context.OrderItems
        .Include(oi => oi.Product)
        .FirstOrDefaultAsync(
            oi => oi.OrderItemId == orderItemId);
  }

  public async Task<IEnumerable<OrderItem>> GetAllAsync()
  {
    return await _context.OrderItems
        .Include(oi => oi.Product)
        .ToListAsync();
  }

  public async Task<IEnumerable<OrderItem>> GetByOrderIdAsync(int orderId)
  {
    return await _context.OrderItems
        .Include(oi => oi.Product)
        .Where(oi => oi.OrderId == orderId)
        .ToListAsync();
  }

  public async Task<Order?> GetOrderByIdAsync(int orderId)
  {
    return await _context.Orders
        .Include(o => o.OrderItems)
        .FirstOrDefaultAsync(o => o.OrderId == orderId);
  }

  public async Task<Product?> GetProductByIdAsync(int productId)
  {
    return await _context.Products
        .FirstOrDefaultAsync(p => p.ProductId == productId);
  }

  public async Task AddAsync(OrderItem orderItem)
  {
    await _context.OrderItems.AddAsync(orderItem);
  }

  public void Update(OrderItem orderItem)
  {
    _context.OrderItems.Update(orderItem);
  }

  public void Delete(OrderItem orderItem)
  {
    _context.OrderItems.Remove(orderItem);
  }

  public async Task SaveChangesAsync()
  {
    await _context.SaveChangesAsync();
  }
}
