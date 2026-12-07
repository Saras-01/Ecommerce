using Ecommerce.API.DTOs.Category;

namespace Ecommerce.API.Services.Interfaces;

public interface ICategoryService
{
    Task<CategoryResponseDto> CreateCategoryAsync(
        CreateCategoryDto categoryDto);

    Task<IEnumerable<CategoryResponseDto>> GetAllCategoriesAsync();

    Task<CategoryResponseDto?> GetCategoryByIdAsync(int id);

    Task<CategoryResponseDto?> UpdateCategoryAsync(
        int id,
        UpdateCategoryDto categoryDto);

    Task<bool> DeleteCategoryAsync(int id);
}