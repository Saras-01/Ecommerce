using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.DTOs.Checkout;

public class CheckoutRequestDto
{
    [Required]
    [StringLength(500, MinimumLength = 5)]
    public string DeliveryAddress { get; set; } = string.Empty;

    [Required]
    public string PaymentMethod { get; set; } = string.Empty;
}