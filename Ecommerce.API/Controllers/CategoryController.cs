using Ecommerce.API.DTOs.Category;
using Ecommerce.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryController : ControllerBase
{
  private readonly ICategoryService _categoryService;

  public CategoryController(ICategoryService categoryService)
  {
    _categoryService = categoryService;
  }

  // POST: api/category
  // Only Admin can create categories
  [HttpPost]
  [Authorize(Roles = "Admin")]
  public async Task<IActionResult> CreateCategory(
      [FromBody] CreateCategoryDto categoryDto)
  {
    try
    {
      var result = await _categoryService.CreateCategoryAsync(categoryDto);

      return CreatedAtAction(
          nameof(GetCategoryById),
          new { id = result.CategoryId },
          result);
    }
    catch (InvalidOperationException ex)
    {
      return Conflict(new { message = ex.Message });
    }
  }

  // GET: api/category
  // Everyone can view categories
  [HttpGet]
  [AllowAnonymous]
  public async Task<IActionResult> GetAllCategories()
  {
    var categories = await _categoryService.GetAllCategoriesAsync();

    return Ok(categories);
  }

  // GET: api/category/1
  // Everyone can view a category by ID
  [HttpGet("{id:int}")]
  [AllowAnonymous]
  public async Task<IActionResult> GetCategoryById(int id)
  {
    var category = await _categoryService.GetCategoryByIdAsync(id);

    if (category == null)
      return NotFound(new { message = "Category not found." });

    return Ok(category);
  }

  // PUT: api/category/1
  // Only Admin can update categories
  [HttpPut("{id:int}")]
  [Authorize(Roles = "Admin")]
  public async Task<IActionResult> UpdateCategory(
      int id,
      [FromBody] UpdateCategoryDto categoryDto)
  {
    try
    {
      var category = await _categoryService.UpdateCategoryAsync(
          id, categoryDto);

      if (category == null)
        return NotFound(new { message = "Category not found." });

      return Ok(category);
    }
    catch (InvalidOperationException ex)
    {
      return Conflict(new { message = ex.Message });
    }
  }

  // DELETE: api/category/1
  // Only Admin can delete categories
  [HttpDelete("{id:int}")]
  [Authorize(Roles = "Admin")]
  public async Task<IActionResult> DeleteCategory(int id)
  {
    var deleted = await _categoryService.DeleteCategoryAsync(id);

    if (!deleted)
      return NotFound(new { message = "Category not found." });

    return NoContent();
  }
}
