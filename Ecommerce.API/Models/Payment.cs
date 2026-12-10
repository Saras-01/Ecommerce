namespace Ecommerce.API.Models;

public class Payment
{
    public int PaymentId { get; set; }

    // Related Order
    public int OrderId { get; set; }

    public Order? Order { get; set; }

    // Payment information
    public decimal Amount { get; set; }

    public string PaymentMethod { get; set; } = string.Empty;

    public string PaymentStatus { get; set; } = "Pending";

    public string TransactionId { get; set; } = string.Empty;

    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
}