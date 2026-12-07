using Ecommerce.API.DTOs.Category;
using Ecommerce.API.Models;
using Ecommerce.API.Repositories.Interfaces;
using Ecommerce.API.Services.Interfaces;

namespace Ecommerce.API.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    // Create Category
    public async Task<CategoryResponseDto> CreateCategoryAsync(
        CreateCategoryDto categoryDto)
    {
        var categories = await _categoryRepository.GetAllAsync();

        bool categoryExists = categories.Any(c =>
            c.CategoryName.Equals(
                categoryDto.CategoryName.Trim(),
                StringComparison.OrdinalIgnoreCase));

        if (categoryExists)
            throw new InvalidOperationException("Category already exists.");

        var category = new Category
        {
            CategoryName = categoryDto.CategoryName.Trim(),
            Description = categoryDto.Description?.Trim(),
            IsActive = true
        };

        var createdCategory =
            await _categoryRepository.CreateAsync(category);

        return MapToResponseDto(createdCategory);
    }

    // Get All Categories
    public async Task<IEnumerable<CategoryResponseDto>> GetAllCategoriesAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();

        return categories.Select(MapToResponseDto);
    }

    // Get Category By ID
    public async Task<CategoryResponseDto?> GetCategoryByIdAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);

        if (category == null)
            return null;

        return MapToResponseDto(category);
    }

    // Update Category
    public async Task<CategoryResponseDto?> UpdateCategoryAsync(
        int id,
        UpdateCategoryDto categoryDto)
    {
        var categories = await _categoryRepository.GetAllAsync();

        bool duplicateExists = categories.Any(c =>
            c.CategoryId != id &&
            c.CategoryName.Equals(
                categoryDto.CategoryName.Trim(),
                StringComparison.OrdinalIgnoreCase));

        if (duplicateExists)
            throw new InvalidOperationException("Category already exists.");

        var category = new Category
        {
            CategoryName = categoryDto.CategoryName.Trim(),
            Description = categoryDto.Description?.Trim(),
            IsActive = categoryDto.IsActive
        };

        var updatedCategory =
            await _categoryRepository.UpdateAsync(id, category);

        if (updatedCategory == null)
            return null;

        return MapToResponseDto(updatedCategory);
    }

    // Delete Category
    public async Task<bool> DeleteCategoryAsync(int id)
    {
        return await _categoryRepository.DeleteAsync(id);
    }

    // Entity to DTO Mapping
    private static CategoryResponseDto MapToResponseDto(Category category)
    {
        return new CategoryResponseDto
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            Description = category.Description,
            IsActive = category.IsActive
        };
    }
}