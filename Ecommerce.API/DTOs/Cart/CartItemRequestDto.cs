using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.DTOs.Cart;

public class CartItemRequestDto
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Product ID must be greater than zero.")]
    public int ProductId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
    public int Quantity { get; set; }
}