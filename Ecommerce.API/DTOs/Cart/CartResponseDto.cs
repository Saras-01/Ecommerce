namespace Ecommerce.API.DTOs.Cart;

public class CartResponseDto
{
  public int CartId { get; set; }

  public List<CartItemResponseDto> CartItems { get; set; }
      = new();

  public decimal TotalAmount { get; set; }
}
