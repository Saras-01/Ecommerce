
namespace Ecommerce.API.Models;

public class OrderItem
{
  public int OrderItemId { get; set; }

  public int OrderId { get; set; }

  public Order? Order { get; set; }

  public int ProductId { get; set; }

  public Product? Product { get; set; }

  public int Quantity { get; set; }

  // Price captured when the order is placed
  public decimal UnitPrice { get; set; }

  // Quantity multiplied by UnitPrice
  public decimal SubTotal { get; set; }
}
