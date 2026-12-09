using Ecommerce.API.Models;

namespace Ecommerce.API.Repositories.Interfaces;

public interface ICartRepository
{
  Task<Cart?> GetCartByUserIdAsync(int userId);

  Task<CartItem?> GetCartItemAsync(int cartId, int productId);

  Task<Product?> GetProductByIdAsync(int productId);

  Task AddCartAsync(Cart cart);

  Task AddCartItemAsync(CartItem cartItem);

  Task UpdateCartItemAsync(CartItem cartItem);

  Task RemoveCartItemAsync(CartItem cartItem);

  Task SaveChangesAsync();
}
