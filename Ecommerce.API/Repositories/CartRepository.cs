using Ecommerce.API.Data;
using Ecommerce.API.Models;
using Ecommerce.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Repositories;

public class CartRepository : ICartRepository
{
  private readonly ApplicationDbContext _context;

  public CartRepository(ApplicationDbContext context)
  {
    _context = context;
  }

  public async Task<Cart?> GetCartByUserIdAsync(int userId)
  {
    return await _context.Carts
        .Include(c => c.CartItems)
        .ThenInclude(ci => ci.Product)
        .FirstOrDefaultAsync(c => c.UserId == userId);
  }

  public async Task<CartItem?> GetCartItemAsync(
      int cartId, int productId)
  {
    return await _context.CartItems
        .FirstOrDefaultAsync(ci =>
            ci.CartId == cartId &&
            ci.ProductId == productId);
  }

  public async Task<Product?> GetProductByIdAsync(int productId)
  {
    return await _context.Products
        .FirstOrDefaultAsync(p => p.ProductId == productId);
  }

  public async Task AddCartAsync(Cart cart)
  {
    await _context.Carts.AddAsync(cart);
  }

  public async Task AddCartItemAsync(CartItem cartItem)
  {
    await _context.CartItems.AddAsync(cartItem);
  }

  public Task UpdateCartItemAsync(CartItem cartItem)
  {
    _context.CartItems.Update(cartItem);
    return Task.CompletedTask;
  }

  public Task RemoveCartItemAsync(CartItem cartItem)
  {
    _context.CartItems.Remove(cartItem);
    return Task.CompletedTask;
  }

  public async Task SaveChangesAsync()
  {
    await _context.SaveChangesAsync();
  }
}
