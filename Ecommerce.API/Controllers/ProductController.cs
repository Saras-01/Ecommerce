using Ecommerce.API.DTOs.Product;
using Ecommerce.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
  private readonly IProductService _productService;

  public ProductController(IProductService productService)
  {
    _productService = productService;
  }

  [HttpPost]
  public async Task<IActionResult> CreateProduct(
      CreateProductDto productDto)
  {
    try
    {
      var result = await _productService.CreateProductAsync(productDto);

      return CreatedAtAction(
          nameof(GetProductById),
          new { id = result.ProductId },
          result);
    }
    catch (InvalidOperationException ex)
    {
      return BadRequest(new { message = ex.Message });
    }
  }

  [HttpGet]
  public async Task<IActionResult> GetAllProducts()
  {
    var products = await _productService.GetAllProductsAsync();

    return Ok(products);
  }

  [HttpGet("{id:int}")]
  public async Task<IActionResult> GetProductById(int id)
  {
    var product = await _productService.GetProductByIdAsync(id);

    if (product == null)
      return NotFound(new { message = "Product not found." });

    return Ok(product);
  }

  [HttpPut("{id:int}")]
  public async Task<IActionResult> UpdateProduct(
      int id,
      UpdateProductDto productDto)
  {
    try
    {
      var result = await _productService.UpdateProductAsync(id, productDto);

      if (result == null)
        return NotFound(new { message = "Product not found." });

      return Ok(result);
    }
    catch (InvalidOperationException ex)
    {
      return BadRequest(new { message = ex.Message });
    }
  }

  [HttpDelete("{id:int}")]
  public async Task<IActionResult> DeleteProduct(int id)
  {
    var deleted = await _productService.DeleteProductAsync(id);

    if (!deleted)
      return NotFound(new { message = "Product not found." });

    return NoContent();
  }
}
