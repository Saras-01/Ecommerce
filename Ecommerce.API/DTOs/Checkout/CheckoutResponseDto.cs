namespace Ecommerce.API.DTOs.Checkout;

public class CheckoutResponseDto
{
    public int OrderId { get; set; }

    public int UserId { get; set; }

    public DateTime OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string OrderStatus { get; set; } = string.Empty;

    public string DeliveryAddress { get; set; } = string.Empty;

    public string PaymentStatus { get; set; } = string.Empty;

    public string TransactionId { get; set; } = string.Empty;

    public List<CheckoutItemResponseDto> Items { get; set; } = new();
}

public class CheckoutItemResponseDto
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal Subtotal { get; set; }
}
