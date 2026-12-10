using Ecommerce.API.DTOs.OrderItem;
using Ecommerce.API.Models;
using Ecommerce.API.Repositories.Interfaces;
using Ecommerce.API.Services.Interfaces;

namespace Ecommerce.API.Services;

public class OrderItemService : IOrderItemService
{
  private readonly IOrderItemRepository _repository;

  public OrderItemService(IOrderItemRepository repository)
  {
    _repository = repository;
  }

  public async Task<OrderItemResponseDto?> GetByIdAsync(int orderItemId)
  {
    var item = await _repository.GetByIdAsync(orderItemId);

    if (item == null)
      return null;

    return MapToDto(item);
  }

  public async Task<IEnumerable<OrderItemResponseDto>> GetAllAsync()
  {
    var items = await _repository.GetAllAsync();

    return items.Select(MapToDto);
  }

  public async Task<IEnumerable<OrderItemResponseDto>> GetByOrderIdAsync(
      int orderId)
  {
    var items = await _repository.GetByOrderIdAsync(orderId);

    return items.Select(MapToDto);
  }

  public async Task<OrderItemResponseDto?> CreateAsync(
      CreateOrderItemDto dto)
  {
    if (dto.Quantity <= 0)
      throw new ArgumentException(
          "Quantity must be greater than zero.");

    var order = await _repository.GetOrderByIdAsync(dto.OrderId);

    if (order == null)
      return null;

    if (order.OrderStatus != "Pending")
      throw new InvalidOperationException(
          "Items can only be added to pending orders.");

    var product = await _repository.GetProductByIdAsync(dto.ProductId);

    if (product == null)
      throw new KeyNotFoundException("Product not found.");

    // Assumes Product has a Price property.
    var unitPrice = product.Price;

    var subtotal = unitPrice * dto.Quantity;

    var orderItem = new OrderItem
    {
      OrderId = dto.OrderId,
      ProductId = dto.ProductId,
      Quantity = dto.Quantity,
      UnitPrice = unitPrice,
      Subtotal = subtotal
    };

    await _repository.AddAsync(orderItem);

    // Update the parent order total.
    order.TotalAmount += subtotal;

    await _repository.SaveChangesAsync();

    // Load product navigation for response.
    orderItem.Product = product;

    return MapToDto(orderItem);
  }

  public async Task<bool> UpdateAsync(
      int orderItemId,
      UpdateOrderItemDto dto)
  {
    if (dto.Quantity <= 0)
      throw new ArgumentException(
          "Quantity must be greater than zero.");

    var item = await _repository.GetByIdAsync(orderItemId);

    if (item == null)
      return false;

    var order = await _repository.GetOrderByIdAsync(item.OrderId);

    if (order == null)
      return false;

    if (order.OrderStatus != "Pending")
      throw new InvalidOperationException(
          "Only pending orders can be modified.");

    var oldSubtotal = item.Subtotal;

    item.Quantity = dto.Quantity;

    // Retain the historical purchase price.
    item.Subtotal = item.UnitPrice * item.Quantity;

    order.TotalAmount += item.Subtotal - oldSubtotal;

    _repository.Update(item);

    await _repository.SaveChangesAsync();

    return true;
  }

  public async Task<bool> DeleteAsync(int orderItemId)
  {
    var item = await _repository.GetByIdAsync(orderItemId);

    if (item == null)
      return false;

    var order = await _repository.GetOrderByIdAsync(item.OrderId);

    if (order == null)
      return false;

    if (order.OrderStatus != "Pending")
      throw new InvalidOperationException(
          "Only pending orders can be modified.");

    order.TotalAmount -= item.Subtotal;

    _repository.Delete(item);

    await _repository.SaveChangesAsync();

    return true;
  }

  private static OrderItemResponseDto MapToDto(OrderItem item)
  {
    return new OrderItemResponseDto
    {
      OrderItemId = item.OrderItemId,
      OrderId = item.OrderId,
      ProductId = item.ProductId,
      ProductName = item.Product?.ProductName ?? string.Empty,
      Quantity = item.Quantity,
      UnitPrice = item.UnitPrice,
      Subtotal = item.Subtotal
    };
  }
}
