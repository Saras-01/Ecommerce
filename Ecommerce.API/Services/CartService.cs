using Ecommerce.API.DTOs.Cart;
using Ecommerce.API.Models;
using Ecommerce.API.Repositories.Interfaces;
using Ecommerce.API.Services.Interfaces;

namespace Ecommerce.API.Services;

public class CartService : ICartService
{
  private readonly ICartRepository _cartRepository;

  public CartService(ICartRepository cartRepository)
  {
    _cartRepository = cartRepository;
  }

  // Get customer cart
  public async Task<CartResponseDto> GetCartAsync(int userId)
  {
    var cart = await _cartRepository.GetCartByUserIdAsync(userId);

    if (cart == null)
    {
      return new CartResponseDto();
    }

    return MapToResponse(cart);
  }

  // Add product to cart
  public async Task<CartResponseDto> AddToCartAsync(
      int userId, CartItemRequestDto request)
  {
    if (request.Quantity <= 0)
      throw new ArgumentException("Quantity must be greater than zero.");

    var product = await _cartRepository.GetProductByIdAsync(
        request.ProductId);

    if (product == null)
      throw new KeyNotFoundException("Product not found.");

    if (!product.IsActive)
      throw new InvalidOperationException("Product is unavailable.");

    if (product.StockQuantity <= 0)
      throw new InvalidOperationException("Product is out of stock.");

    var cart = await _cartRepository.GetCartByUserIdAsync(userId);

    if (cart == null)
    {
      cart = new Cart
      {
        UserId = userId
      };

      await _cartRepository.AddCartAsync(cart);
      await _cartRepository.SaveChangesAsync();
    }

    var existingItem = await _cartRepository.GetCartItemAsync(
        cart.CartId, request.ProductId);

    if (existingItem != null)
    {
      int updatedQuantity = existingItem.Quantity + request.Quantity;

      if (updatedQuantity > product.StockQuantity)
        throw new InvalidOperationException("Insufficient stock.");

      existingItem.Quantity = updatedQuantity;
      existingItem.UnitPrice = product.Price;

      await _cartRepository.UpdateCartItemAsync(existingItem);
    }
    else
    {
      if (request.Quantity > product.StockQuantity)
        throw new InvalidOperationException("Insufficient stock.");

      var cartItem = new CartItem
      {
        CartId = cart.CartId,
        ProductId = product.ProductId,
        Quantity = request.Quantity,
        UnitPrice = product.Price
      };

      await _cartRepository.AddCartItemAsync(cartItem);
    }

    await _cartRepository.SaveChangesAsync();

    return await GetCartAsync(userId);
  }

  // Update cart item quantity
  public async Task<CartResponseDto> UpdateCartItemAsync(
      int userId, int cartItemId, int quantity)
  {
    if (quantity <= 0)
      throw new ArgumentException("Quantity must be greater than zero.");

    var cart = await _cartRepository.GetCartByUserIdAsync(userId);

    var item = cart?.CartItems
        .FirstOrDefault(ci => ci.CartItemId == cartItemId);

    if (item == null)
      throw new KeyNotFoundException("Cart item not found.");

    if (item.Product == null || !item.Product.IsActive)
      throw new InvalidOperationException("Product is unavailable.");

    if (quantity > item.Product.StockQuantity)
      throw new InvalidOperationException("Insufficient stock.");

    item.Quantity = quantity;
    item.UnitPrice = item.Product.Price;

    await _cartRepository.UpdateCartItemAsync(item);
    await _cartRepository.SaveChangesAsync();

    return await GetCartAsync(userId);
  }

  // Remove item from cart
  public async Task<CartResponseDto> RemoveCartItemAsync(
      int userId, int cartItemId)
  {
    var cart = await _cartRepository.GetCartByUserIdAsync(userId);

    var item = cart?.CartItems
        .FirstOrDefault(ci => ci.CartItemId == cartItemId);

    if (item == null)
      throw new KeyNotFoundException("Cart item not found.");

    await _cartRepository.RemoveCartItemAsync(item);
    await _cartRepository.SaveChangesAsync();

    return await GetCartAsync(userId);
  }

  // Clear entire cart
  public async Task ClearCartAsync(int userId)
  {
    var cart = await _cartRepository.GetCartByUserIdAsync(userId);

    if (cart == null)
      return;

    foreach (var item in cart.CartItems.ToList())
    {
      await _cartRepository.RemoveCartItemAsync(item);
    }

    await _cartRepository.SaveChangesAsync();
  }

  // Convert entity to response DTO
  private static CartResponseDto MapToResponse(Cart cart)
  {
    var items = cart.CartItems.Select(item =>
        new CartItemResponseDto
        {
          CartItemId = item.CartItemId,
          ProductId = item.ProductId,
          ProductName = item.Product?.ProductName ?? string.Empty,
          UnitPrice = item.UnitPrice,
          Quantity = item.Quantity,
          SubTotal = item.UnitPrice * item.Quantity
        }).ToList();

    return new CartResponseDto
    {
      CartId = cart.CartId,
      CartItems = items,
      TotalAmount = items.Sum(item => item.SubTotal)
    };
  }
}
