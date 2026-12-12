using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.DTOs.Inventory;

public class StockAdjustmentDto
{
    [Required]
    [Range(-1000000, 1000000, ErrorMessage = "Adjustment quantity is outside the allowed range.")]
    [NotEqualToZero]
    public int AdjustmentQuantity { get; set; }
}

public sealed class NotEqualToZeroAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        return value is int number && number != 0;
    }
}