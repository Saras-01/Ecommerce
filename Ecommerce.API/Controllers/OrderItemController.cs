using Ecommerce.API.DTOs.OrderItem;
using Ecommerce.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class OrderItemController : ControllerBase
{
  private readonly IOrderItemService _service;

  public OrderItemController(IOrderItemService service)
  {
    _service = service;
  }

  // GET: api/orderitem
  [HttpGet]
  public async Task<IActionResult> GetAll()
  {
    var items = await _service.GetAllAsync();

    return Ok(items);
  }

  // GET: api/orderitem/5
  [HttpGet("{id}")]
  public async Task<IActionResult> GetById(int id)
  {
    var item = await _service.GetByIdAsync(id);

    if (item == null)
      return NotFound(new
      {
        message = "Order item not found."
      });

    return Ok(item);
  }

  // GET: api/orderitem/order/1
  [HttpGet("order/{orderId}")]
  public async Task<IActionResult> GetByOrderId(int orderId)
  {
    var items = await _service.GetByOrderIdAsync(orderId);

    return Ok(items);
  }

  // POST: api/orderitem
  [HttpPost]
  public async Task<IActionResult> Create(CreateOrderItemDto dto)
  {
    try
    {
      var item = await _service.CreateAsync(dto);

      if (item == null)
        return NotFound(new
        {
          message = "Order not found."
        });

      return CreatedAtAction(
          nameof(GetById),
          new { id = item.OrderItemId },
          item);
    }
    catch (ArgumentException ex)
    {
      return BadRequest(new { message = ex.Message });
    }
    catch (KeyNotFoundException ex)
    {
      return NotFound(new { message = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
      return BadRequest(new { message = ex.Message });
    }
  }

  // PUT: api/orderitem/5
  [HttpPut("{id}")]
  public async Task<IActionResult> Update(
      int id,
      UpdateOrderItemDto dto)
  {
    try
    {
      var updated = await _service.UpdateAsync(id, dto);

      if (!updated)
        return NotFound(new
        {
          message = "Order item not found."
        });

      return Ok(new
      {
        message = "Order item updated successfully."
      });
    }
    catch (ArgumentException ex)
    {
      return BadRequest(new { message = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
      return BadRequest(new { message = ex.Message });
    }
  }

  // DELETE: api/orderitem/5
  [HttpDelete("{id}")]
  public async Task<IActionResult> Delete(int id)
  {
    try
    {
      var deleted = await _service.DeleteAsync(id);

      if (!deleted)
        return NotFound(new
        {
          message = "Order item not found."
        });

      return Ok(new
      {
        message = "Order item deleted successfully."
      });
    }
    catch (InvalidOperationException ex)
    {
      return BadRequest(new { message = ex.Message });
    }
  }
}
