using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.DTOs.Payment;

public class ProcessPaymentDto
{
    [Required]
    [RegularExpression(
        "^(UPI|Card|NetBanking|Wallet)$",
        ErrorMessage = "Payment method must be UPI, Card, NetBanking, or Wallet.")]
    public string PaymentMethod { get; set; } = string.Empty;
}