using Ecommerce.API.DTOs.Product;
using Ecommerce.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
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

  // Only Admin can create products
  [HttpPost]
  [Authorize(Roles = "Admin")]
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

  // Everyone can view all products
  [HttpGet]
  [AllowAnonymous]
  public async Task<IActionResult> GetAllProducts()
  {
    var products = await _productService.GetAllProductsAsync();

    return Ok(products);
  }

  // Search, Filter, Sort and Paginate Products
  [HttpGet("search")]
  [AllowAnonymous]
  public async Task<IActionResult> SearchProducts(
      [FromQuery] ProductQueryParametersDto parameters)
  {
    try
    {
      var result = await _productService.GetProductsAsync(parameters);

      return Ok(result);
    }
    catch (ArgumentException ex)
    {
      return BadRequest(new { message = ex.Message });
    }
  }

  // Everyone can view a product by ID
  [HttpGet("{id:int}")]
  [AllowAnonymous]
  public async Task<IActionResult> GetProductById(int id)
  {
    var product = await _productService.GetProductByIdAsync(id);

    if (product == null)
      return NotFound(new { message = "Product not found." });

    return Ok(product);
  }

  // Only Admin can update products
  [HttpPut("{id:int}")]
  [Authorize(Roles = "Admin")]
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

  // Only Admin can delete products
  [HttpDelete("{id:int}")]
  [Authorize(Roles = "Admin")]
  public async Task<IActionResult> DeleteProduct(int id)
  {
    var deleted = await _productService.DeleteProductAsync(id);

    if (!deleted)
      return NotFound(new { message = "Product not found." });

    return NoContent();
  }
}
