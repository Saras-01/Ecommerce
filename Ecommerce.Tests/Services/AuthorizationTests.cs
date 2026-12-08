using Ecommerce.API.Controllers;
using Microsoft.AspNetCore.Authorization;
using Xunit;

namespace Ecommerce.Tests.Services;

public class AuthorizationTests
{
  // TEST 1: Product creation should require Admin

  [Fact]
  public void ProductController_CreateProduct_RequiresAdmin()
  {
    var method = typeof(ProductController)
        .GetMethod("CreateProduct");

    Assert.NotNull(method);

    var attribute = method!
        .GetCustomAttributes(typeof(AuthorizeAttribute), false)
        .Cast<AuthorizeAttribute>()
        .FirstOrDefault();

    Assert.NotNull(attribute);
    Assert.Equal("Admin", attribute!.Roles);
  }

  // TEST 2: Product listing should allow anonymous access

  [Fact]
  public void ProductController_GetAllProducts_AllowsAnonymous()
  {
    var method = typeof(ProductController)
        .GetMethod("GetAllProducts");

    Assert.NotNull(method);

    var attribute = method!
        .GetCustomAttributes(typeof(AllowAnonymousAttribute), false)
        .FirstOrDefault();

    Assert.NotNull(attribute);
  }

  // TEST 3: Category creation should require Admin

  [Fact]
  public void CategoryController_CreateCategory_RequiresAdmin()
  {
    var method = typeof(CategoryController)
        .GetMethod("CreateCategory");

    Assert.NotNull(method);

    var attribute = method!
        .GetCustomAttributes(typeof(AuthorizeAttribute), false)
        .Cast<AuthorizeAttribute>()
        .FirstOrDefault();

    Assert.NotNull(attribute);
    Assert.Equal("Admin", attribute!.Roles);
  }

  // TEST 4: Category listing should allow anonymous access

  [Fact]
  public void CategoryController_GetAllCategories_AllowsAnonymous()
  {
    var method = typeof(CategoryController)
        .GetMethod("GetAllCategories");

    Assert.NotNull(method);

    var attribute = method!
        .GetCustomAttributes(typeof(AllowAnonymousAttribute), false)
        .FirstOrDefault();

    Assert.NotNull(attribute);
  }
}
