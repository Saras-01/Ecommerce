using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.DTOs.Cart;

public class UpdateCartItemRequestDto
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
    public int Quantity { get; set; }
}