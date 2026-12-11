using Ecommerce.API.DTOs.Inventory;
using Ecommerce.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    // POST: api/inventory/5/adjust-stock
    [HttpPost("{id:int}/adjust-stock")]
    public async Task<IActionResult> AdjustStock(
        int id,
        StockAdjustmentDto dto)
    {
        try
        {
            var result = await _inventoryService
                .AdjustStockAsync(id, dto);

            if (result == null)
            {
                return NotFound(new
                {
                    message = "Product not found."
                });
            }

            return Ok(new
            {
                message = "Stock adjusted successfully.",
                inventory = result
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    // GET: api/inventory/low-stock
    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStockProducts()
    {
        try
        {
            var products = await _inventoryService.GetLowStockProductsAsync(10);
            return Ok(products);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/inventory/out-of-stock
    [HttpGet("out-of-stock")]
    public async Task<IActionResult> GetOutOfStockProducts()
    {
        var products = await _inventoryService.GetOutOfStockProductsAsync();
        return Ok(products);
    }

    // GET: api/inventory
    [HttpGet]
    public async Task<IActionResult> GetAllInventory()
    {
        var inventory =
            await _inventoryService.GetAllInventoryAsync();

        return Ok(inventory);
    }

    // GET: api/inventory/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetInventoryById(int id)
    {
        var inventory =
            await _inventoryService.GetInventoryByIdAsync(id);

        if (inventory == null)
            return NotFound(new
            {
                message = "Product inventory not found."
            });

        return Ok(inventory);
    }

    // PUT: api/inventory/5/stock
    [HttpPut("{id:int}/stock")]
    public async Task<IActionResult> UpdateStock(
        int id,
        UpdateStockDto dto)
    {
        try
        {
            var result =
                await _inventoryService.UpdateStockAsync(id, dto);

            if (result == null)
                return NotFound(new
                {
                    message = "Product not found."
                });

            return Ok(new
            {
                message = "Product stock updated successfully.",
                inventory = result
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
}