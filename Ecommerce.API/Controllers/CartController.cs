using System.Security.Claims;
using Ecommerce.API.DTOs.Cart;
using Ecommerce.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Customer")]
public class CartController : ControllerBase
{
  private readonly ICartService _cartService;

  public CartController(ICartService cartService)
  {
    _cartService = cartService;
  }

  // Get logged-in customer's cart
  [HttpGet]
  public async Task<IActionResult> GetCart()
  {
    var userId = GetUserId();

    if (userId == null)
      return Unauthorized();

    var cart = await _cartService.GetCartAsync(userId.Value);

    return Ok(cart);
  }

  // Add product to cart
  [HttpPost("items")]
  public async Task<IActionResult> AddToCart(
      [FromBody] CartItemRequestDto request)
  {
    var userId = GetUserId();

    if (userId == null)
      return Unauthorized();

    try
    {
      var cart = await _cartService.AddToCartAsync(
          userId.Value, request);

      return Ok(cart);
    }
    catch (KeyNotFoundException ex)
    {
      return NotFound(new { message = ex.Message });
    }
    catch (ArgumentException ex)
    {
      return BadRequest(new { message = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
      return BadRequest(new { message = ex.Message });
    }
  }

  // Update cart item quantity
  [HttpPut("items/{cartItemId:int}")]
  public async Task<IActionResult> UpdateCartItem(
      int cartItemId,
      [FromBody] UpdateCartItemRequestDto request)
  {
    var userId = GetUserId();

    if (userId == null)
      return Unauthorized();

    try
    {
      var cart = await _cartService.UpdateCartItemAsync(
          userId.Value,
          cartItemId,
          request.Quantity);

      return Ok(cart);
    }
    catch (KeyNotFoundException ex)
    {
      return NotFound(new { message = ex.Message });
    }
    catch (ArgumentException ex)
    {
      return BadRequest(new { message = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
      return BadRequest(new { message = ex.Message });
    }
  }

  // Remove one item from cart
  [HttpDelete("items/{cartItemId:int}")]
  public async Task<IActionResult> RemoveCartItem(int cartItemId)
  {
    var userId = GetUserId();

    if (userId == null)
      return Unauthorized();

    try
    {
      var cart = await _cartService.RemoveCartItemAsync(
          userId.Value, cartItemId);

      return Ok(cart);
    }
    catch (KeyNotFoundException ex)
    {
      return NotFound(new { message = ex.Message });
    }
  }

  // Clear entire cart
  [HttpDelete("clear")]
  public async Task<IActionResult> ClearCart()
  {
    var userId = GetUserId();

    if (userId == null)
      return Unauthorized();

    await _cartService.ClearCartAsync(userId.Value);

    return Ok(new { message = "Cart cleared successfully." });
  }

  // Get authenticated user ID from JWT
  private int? GetUserId()
  {
    var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)
                      ?? User.FindFirst("sub");

    if (userIdClaim == null)
      return null;

    return int.TryParse(userIdClaim.Value, out var userId)
        ? userId
        : null;
  }
}
