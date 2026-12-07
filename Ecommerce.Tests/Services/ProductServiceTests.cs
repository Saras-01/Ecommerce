using Ecommerce.API.DTOs.Product;
using Ecommerce.API.Models;
using Ecommerce.API.Repositories.Interfaces;
using Ecommerce.API.Services;
using Moq;
using Xunit;

namespace Ecommerce.Tests.Services;

public class ProductServiceTests
{
  private readonly Mock<IProductRepository> _mockProductRepository;
  private readonly Mock<ICategoryRepository> _mockCategoryRepository;
  private readonly ProductService _productService;

  public ProductServiceTests()
  {
    _mockProductRepository = new Mock<IProductRepository>();
    _mockCategoryRepository = new Mock<ICategoryRepository>();

    _productService = new ProductService(
        _mockProductRepository.Object,
        _mockCategoryRepository.Object);
  }

  // 1. Create Product Successfully

  [Fact]
  public async Task CreateProductAsync_ShouldCreateProduct_WhenValidDataProvided()
  {
    var category = new Category
    {
      CategoryId = 1,
      CategoryName = "Electronics",
      IsActive = true
    };

    var productDto = new CreateProductDto
    {
      ProductName = "Laptop",
      Description = "Dell Laptop",
      Price = 55000,
      StockQuantity = 10,
      CategoryId = 1
    };

    _mockCategoryRepository.Setup(r => r.GetByIdAsync(1))
        .ReturnsAsync(category);

    _mockProductRepository.Setup(r => r.CreateAsync(It.IsAny<Product>()))
        .ReturnsAsync((Product product) =>
        {
          product.ProductId = 1;
          return product;
        });

    var result = await _productService.CreateProductAsync(productDto);

    Assert.NotNull(result);
    Assert.Equal(1, result.ProductId);
    Assert.Equal("Laptop", result.ProductName);
    Assert.Equal(55000, result.Price);
    Assert.Equal("Electronics", result.CategoryName);

    _mockProductRepository.Verify(
        r => r.CreateAsync(It.IsAny<Product>()),
        Times.Once);
  }

  // 2. Create Product With Invalid Category

  [Fact]
  public async Task CreateProductAsync_ShouldThrowException_WhenCategoryDoesNotExist()
  {
    var productDto = new CreateProductDto
    {
      ProductName = "Laptop",
      Description = "Dell Laptop",
      Price = 55000,
      StockQuantity = 10,
      CategoryId = 999
    };

    _mockCategoryRepository.Setup(r => r.GetByIdAsync(999))
        .ReturnsAsync((Category?)null);

    await Assert.ThrowsAsync<InvalidOperationException>(
        () => _productService.CreateProductAsync(productDto));

    _mockProductRepository.Verify(
        r => r.CreateAsync(It.IsAny<Product>()),
        Times.Never);
  }

  // 3. Get All Products

  [Fact]
  public async Task GetAllProductsAsync_ShouldReturnAllProducts()
  {
    var products = new List<Product>
        {
            new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Price = 55000,
                StockQuantity = 10,
                CategoryId = 1,
                Category = new Category
                {
                    CategoryId = 1,
                    CategoryName = "Electronics"
                }
            },
            new Product
            {
                ProductId = 2,
                ProductName = "Shirt",
                Price = 1200,
                StockQuantity = 20,
                CategoryId = 2,
                Category = new Category
                {
                    CategoryId = 2,
                    CategoryName = "Clothing"
                }
            }
        };

    _mockProductRepository.Setup(r => r.GetAllAsync())
        .ReturnsAsync(products);

    var result = (await _productService.GetAllProductsAsync()).ToList();

    Assert.Equal(2, result.Count);
    Assert.Equal("Laptop", result[0].ProductName);
    Assert.Equal("Electronics", result[0].CategoryName);
    Assert.Equal("Shirt", result[1].ProductName);

    _mockProductRepository.Verify(
        r => r.GetAllAsync(),
        Times.Once);
  }

  // 4. Get Product By ID Successfully

  [Fact]
  public async Task GetProductByIdAsync_ShouldReturnProduct_WhenProductExists()
  {
    var product = new Product
    {
      ProductId = 1,
      ProductName = "Laptop",
      Price = 55000,
      StockQuantity = 10,
      CategoryId = 1,
      Category = new Category
      {
        CategoryId = 1,
        CategoryName = "Electronics"
      }
    };

    _mockProductRepository.Setup(r => r.GetByIdAsync(1))
        .ReturnsAsync(product);

    var result = await _productService.GetProductByIdAsync(1);

    Assert.NotNull(result);
    Assert.Equal(1, result.ProductId);
    Assert.Equal("Laptop", result.ProductName);
    Assert.Equal("Electronics", result.CategoryName);

    _mockProductRepository.Verify(
        r => r.GetByIdAsync(1),
        Times.Once);
  }

  // 5. Get Product By Invalid ID

  [Fact]
  public async Task GetProductByIdAsync_ShouldReturnNull_WhenProductDoesNotExist()
  {
    _mockProductRepository.Setup(r => r.GetByIdAsync(999))
        .ReturnsAsync((Product?)null);

    var result = await _productService.GetProductByIdAsync(999);

    Assert.Null(result);

    _mockProductRepository.Verify(
        r => r.GetByIdAsync(999),
        Times.Once);
  }

  // 6. Update Product Successfully

  [Fact]
  public async Task UpdateProductAsync_ShouldUpdateProduct_WhenProductExists()
  {
    var category = new Category
    {
      CategoryId = 1,
      CategoryName = "Electronics"
    };

    var updateDto = new UpdateProductDto
    {
      ProductName = "Updated Laptop",
      Description = "Updated Dell Laptop",
      Price = 60000,
      StockQuantity = 15,
      CategoryId = 1,
      IsActive = true
    };

    _mockCategoryRepository.Setup(r => r.GetByIdAsync(1))
        .ReturnsAsync(category);

    _mockProductRepository.Setup(
        r => r.UpdateAsync(1, It.IsAny<Product>()))
        .ReturnsAsync((int id, Product product) =>
        {
          product.ProductId = id;
          return product;
        });

    var result = await _productService.UpdateProductAsync(1, updateDto);

    Assert.NotNull(result);
    Assert.Equal("Updated Laptop", result.ProductName);
    Assert.Equal(60000, result.Price);
    Assert.Equal(15, result.StockQuantity);
    Assert.Equal("Electronics", result.CategoryName);

    _mockProductRepository.Verify(
        r => r.UpdateAsync(1, It.IsAny<Product>()),
        Times.Once);
  }

  // 7. Update Product That Does Not Exist

  [Fact]
  public async Task UpdateProductAsync_ShouldReturnNull_WhenProductDoesNotExist()
  {
    var category = new Category
    {
      CategoryId = 1,
      CategoryName = "Electronics"
    };

    var updateDto = new UpdateProductDto
    {
      ProductName = "Updated Laptop",
      Description = "Updated description",
      Price = 60000,
      StockQuantity = 15,
      CategoryId = 1,
      IsActive = true
    };

    _mockCategoryRepository.Setup(r => r.GetByIdAsync(1))
        .ReturnsAsync(category);

    _mockProductRepository.Setup(
        r => r.UpdateAsync(999, It.IsAny<Product>()))
        .ReturnsAsync((Product?)null);

    var result = await _productService.UpdateProductAsync(999, updateDto);

    Assert.Null(result);

    _mockProductRepository.Verify(
        r => r.UpdateAsync(999, It.IsAny<Product>()),
        Times.Once);
  }

  // 8. Update Product With Invalid Category

  [Fact]
  public async Task UpdateProductAsync_ShouldThrowException_WhenCategoryDoesNotExist()
  {
    var updateDto = new UpdateProductDto
    {
      ProductName = "Updated Laptop",
      Description = "Updated description",
      Price = 60000,
      StockQuantity = 15,
      CategoryId = 999,
      IsActive = true
    };

    _mockCategoryRepository.Setup(r => r.GetByIdAsync(999))
        .ReturnsAsync((Category?)null);

    await Assert.ThrowsAsync<InvalidOperationException>(
        () => _productService.UpdateProductAsync(1, updateDto));

    _mockProductRepository.Verify(
        r => r.UpdateAsync(1, It.IsAny<Product>()),
        Times.Never);
  }

  // 9. Delete Product Successfully

  [Fact]
  public async Task DeleteProductAsync_ShouldReturnTrue_WhenProductExists()
  {
    _mockProductRepository.Setup(r => r.DeleteAsync(1))
        .ReturnsAsync(true);

    var result = await _productService.DeleteProductAsync(1);

    Assert.True(result);

    _mockProductRepository.Verify(
        r => r.DeleteAsync(1),
        Times.Once);
  }

  // 10. Delete Product That Does Not Exist

  [Fact]
  public async Task DeleteProductAsync_ShouldReturnFalse_WhenProductDoesNotExist()
  {
    _mockProductRepository.Setup(r => r.DeleteAsync(999))
        .ReturnsAsync(false);

    var result = await _productService.DeleteProductAsync(999);

    Assert.False(result);

    _mockProductRepository.Verify(
        r => r.DeleteAsync(999),
        Times.Once);
  }
}
