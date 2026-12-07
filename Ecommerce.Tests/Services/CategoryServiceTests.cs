
using Ecommerce.API.DTOs.Category;
using Ecommerce.API.Models;
using Ecommerce.API.Repositories.Interfaces;
using Ecommerce.API.Services;
using Moq;

namespace Ecommerce.Tests.Services;

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> _mockRepository;
    private readonly CategoryService _categoryService;

    public CategoryServiceTests()
    {
        _mockRepository = new Mock<ICategoryRepository>();

        _categoryService = new CategoryService(
            _mockRepository.Object);
    }

    // Test 1: Successfully create a category
    [Fact]
    public async Task CreateCategoryAsync_ShouldCreateCategory_WhenValidDataProvided()
    {
        // Arrange
        var categoryDto = new CreateCategoryDto
        {
            CategoryName = "Electronics",
            Description = "Electronic products"
        };

        _mockRepository
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<Category>());

        _mockRepository
            .Setup(r => r.CreateAsync(It.IsAny<Category>()))
            .ReturnsAsync((Category category) =>
            {
                category.CategoryId = 1;
                return category;
            });

        // Act
        var result = await _categoryService.CreateCategoryAsync(categoryDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.CategoryId);
        Assert.Equal("Electronics", result.CategoryName);
        Assert.Equal("Electronic products", result.Description);

        _mockRepository.Verify(
            r => r.CreateAsync(It.IsAny<Category>()),
            Times.Once);
    }

    // Test 2: Reject duplicate category
    [Fact]
    public async Task CreateCategoryAsync_ShouldThrowException_WhenCategoryAlreadyExists()
    {
        // Arrange
        var categoryDto = new CreateCategoryDto
        {
            CategoryName = "Electronics",
            Description = "Electronic products"
        };

        var existingCategories = new List<Category>
        {
            new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics",
                Description = "Electronic products",
                IsActive = true
            }
        };

        _mockRepository
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(existingCategories);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _categoryService.CreateCategoryAsync(categoryDto));

        // Verify repository CreateAsync is never called
        _mockRepository.Verify(
            r => r.CreateAsync(It.IsAny<Category>()),
            Times.Never);
    }

    [Fact]
    public async Task GetAllCategoriesAsync_ShouldReturnAllCategories()
    {
        var categories = new List<Category>
    {
        new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics",
            Description = "Electronic products",
            IsActive = true
        },
        new Category
        {
            CategoryId = 2,
            CategoryName = "Clothing",
            Description = "Clothing products",
            IsActive = true
        }
    };

        _mockRepository.Setup(r => r.GetAllAsync())
            .ReturnsAsync(categories);

        var result = await _categoryService.GetAllCategoriesAsync();

        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
        Assert.Contains(result, c => c.CategoryName == "Electronics");
        Assert.Contains(result, c => c.CategoryName == "Clothing");

        _mockRepository.Verify(
            r => r.GetAllAsync(),
            Times.Once);
    }
    [Fact]
    public async Task GetCategoryByIdAsync_ShouldReturnCategory_WhenCategoryExists()
    {
        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics",
            Description = "Electronic products",
            IsActive = true
        };

        _mockRepository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(category);

        var result = await _categoryService.GetCategoryByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.CategoryId);
        Assert.Equal("Electronics", result.CategoryName);

        _mockRepository.Verify(
            r => r.GetByIdAsync(1),
            Times.Once);
    }
    [Fact]
    public async Task GetCategoryByIdAsync_ShouldReturnNull_WhenCategoryDoesNotExist()
    {
        _mockRepository.Setup(r => r.GetByIdAsync(999))
            .ReturnsAsync((Category?)null);

        var result = await _categoryService.GetCategoryByIdAsync(999);

        Assert.Null(result);

        _mockRepository.Verify(
            r => r.GetByIdAsync(999),
            Times.Once);
    }
    [Fact]
    public async Task UpdateCategoryAsync_ShouldUpdateCategory_WhenCategoryExists()
    {
        var existingCategory = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics",
            Description = "Old description",
            IsActive = true
        };

        var updateDto = new UpdateCategoryDto
        {
            CategoryName = "Updated Electronics",
            Description = "Updated description",
            IsActive = false
        };

        _mockRepository.Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<Category> { existingCategory });

        _mockRepository.Setup(r => r.UpdateAsync(1, It.IsAny<Category>()))
            .ReturnsAsync((int id, Category category) =>
            {
                existingCategory.CategoryName = category.CategoryName;
                existingCategory.Description = category.Description;
                existingCategory.IsActive = category.IsActive;
                return existingCategory;
            });

        var result = await _categoryService.UpdateCategoryAsync(1, updateDto);

        Assert.NotNull(result);
        Assert.Equal("Updated Electronics", result.CategoryName);
        Assert.Equal("Updated description", result.Description);
        Assert.False(result.IsActive);

        _mockRepository.Verify(
            r => r.UpdateAsync(1, It.IsAny<Category>()),
            Times.Once);
    }
    [Fact]
    public async Task UpdateCategoryAsync_ShouldReturnNull_WhenCategoryDoesNotExist()
    {
        var updateDto = new UpdateCategoryDto
        {
            CategoryName = "Updated Electronics",
            Description = "Updated description",
            IsActive = true
        };

        _mockRepository.Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<Category>());

        _mockRepository.Setup(r => r.UpdateAsync(999, It.IsAny<Category>()))
            .ReturnsAsync((Category?)null);

        var result = await _categoryService.UpdateCategoryAsync(999, updateDto);

        Assert.Null(result);

        _mockRepository.Verify(
            r => r.UpdateAsync(999, It.IsAny<Category>()),
            Times.Once);
    }
    [Fact]
    public async Task DeleteCategoryAsync_ShouldReturnTrue_WhenCategoryExists()
    {
        _mockRepository.Setup(r => r.DeleteAsync(1))
            .ReturnsAsync(true);

        var result = await _categoryService.DeleteCategoryAsync(1);

        Assert.True(result);

        _mockRepository.Verify(
            r => r.DeleteAsync(1),
            Times.Once);
    }
    [Fact]
    public async Task DeleteCategoryAsync_ShouldReturnFalse_WhenCategoryDoesNotExist()
    {
        _mockRepository.Setup(r => r.DeleteAsync(999))
            .ReturnsAsync(false);

        var result = await _categoryService.DeleteCategoryAsync(999);

        Assert.False(result);

        _mockRepository.Verify(
            r => r.DeleteAsync(999),
            Times.Once);
    }
    [Fact]
    public async Task UpdateCategoryAsync_ShouldThrowException_WhenCategoryNameAlreadyExists()
    {
        var categories = new List<Category>
    {
        new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        },
        new Category
        {
            CategoryId = 2,
            CategoryName = "Clothing"
        }
    };

        var updateDto = new UpdateCategoryDto
        {
            CategoryName = "Clothing",
            Description = "Updated description",
            IsActive = true
        };

        _mockRepository.Setup(r => r.GetAllAsync())
            .ReturnsAsync(categories);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _categoryService.UpdateCategoryAsync(1, updateDto));

        _mockRepository.Verify(
            r => r.UpdateAsync(1, It.IsAny<Category>()),
            Times.Never);
    }
}