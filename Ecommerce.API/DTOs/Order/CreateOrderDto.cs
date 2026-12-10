namespace Ecommerce.API.DTOs.Order;

public class CreateOrderDto
{
  public decimal TotalAmount { get; set; }

  public string DeliveryAddress { get; set; } = string.Empty;
}
