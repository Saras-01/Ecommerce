
namespace Ecommerce.API.Models;

public class Order
{
  public int OrderId { get; set; }

  // Customer who placed the order
  public int UserId { get; set; }

  public User? User { get; set; }

  // Order information
  public DateTime OrderDate { get; set; } = DateTime.UtcNow;

  public decimal TotalAmount { get; set; }

  public string OrderStatus { get; set; } = "Pending";

  // Delivery information
  public string DeliveryAddress { get; set; } = string.Empty;


  public Payment? Payment { get; set; }
  // Navigation property
  public ICollection<OrderItem> OrderItems { get; set; }
      = new List<OrderItem>();

  public ICollection<Payment> Payments { get; set; }
    = new List<Payment>();
}
