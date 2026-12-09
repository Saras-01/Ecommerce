using Ecommerce.API.DTOs.Cart;

namespace Ecommerce.API.Services.Interfaces;

public interface ICartService
{
  Task<CartResponseDto> GetCartAsync(int userId);

  Task<CartResponseDto> AddToCartAsync(
      int userId, CartItemRequestDto request);

  Task<CartResponseDto> UpdateCartItemAsync(
      int userId, int cartItemId, int quantity);

  Task<CartResponseDto> RemoveCartItemAsync(
      int userId, int cartItemId);

  Task ClearCartAsync(int userId);
}
