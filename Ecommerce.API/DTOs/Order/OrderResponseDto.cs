namespace Ecommerce.API.DTOs.Order;

public class OrderResponseDto
{
  public int OrderId { get; set; }

  public int UserId { get; set; }

  public DateTime OrderDate { get; set; }

  public decimal TotalAmount { get; set; }

  public string OrderStatus { get; set; } = string.Empty;

  public string DeliveryAddress { get; set; } = string.Empty;
}
