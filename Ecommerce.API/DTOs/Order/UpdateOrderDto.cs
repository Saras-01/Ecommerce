namespace Ecommerce.API.DTOs.Order;

public class UpdateOrderDto
{
  public string OrderStatus { get; set; } = string.Empty;

  public string DeliveryAddress { get; set; } = string.Empty;
}
