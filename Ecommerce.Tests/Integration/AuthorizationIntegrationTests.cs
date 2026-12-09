
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Ecommerce.API.Data;
using Ecommerce.API.DTOs.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Ecommerce.Tests.Integration;

public class AuthorizationIntegrationTests
    : IClassFixture<EcommerceWebApplicationFactory>
{
  private readonly HttpClient _client;
  private readonly EcommerceWebApplicationFactory _factory;

  public AuthorizationIntegrationTests(
      EcommerceWebApplicationFactory factory)
  {
    _factory = factory;
    _client = factory.CreateClient();

    // Create the SQLite database schema for testing.
    using var scope = factory.Services.CreateScope();

    var dbContext =
        scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    dbContext.Database.EnsureCreated();
  }

  [Fact]
  public async Task GetCategories_WithoutToken_ReturnsOk()
  {
    // Act
    var response = await _client.GetAsync("/api/Category");

    // Assert
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
  }

  [Fact]
  public async Task CreateCategory_WithoutToken_ReturnsUnauthorized()
  {
    // Arrange
    var content = new StringContent(
        "{}",
        Encoding.UTF8,
        "application/json");

    // Act
    var response = await _client.PostAsync(
        "/api/Category",
        content);

    // Assert
    Assert.Equal(
        HttpStatusCode.Unauthorized,
        response.StatusCode);
  }

  [Fact]
  public async Task CreateCategory_WithCustomerToken_ReturnsForbidden()
  {
    var email = $"customer{Guid.NewGuid():N}@example.com";

    // Arrange - Register a customer.
    var registerRequest = new RegisterDto
    {
      Name = "Test Customer",
      Email = email,
      Password = "Test@12345",
      ConfirmPassword = "Test@12345"
    };

    // Act - Register
    var registerResponse = await _client.PostAsJsonAsync(
        "/api/Auth/register",
        registerRequest);

    // Assert - Registration
    Assert.Equal(
        HttpStatusCode.OK,
        registerResponse.StatusCode);

    // Simulate Admin approval in the test database.
    using (var scope = _factory.Services.CreateScope())
    {
      var dbContext =
          scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

      var customer = await dbContext.Users
          .FirstOrDefaultAsync(u => u.Email == email);

      Assert.NotNull(customer);

      customer.IsApproved = true;

      await dbContext.SaveChangesAsync();
    }

    // Arrange - Login
    var loginRequest = new LoginDto
    {
      Email = email,
      Password = "Test@12345"
    };

    // Act - Login
    var loginResponse = await _client.PostAsJsonAsync(
        "/api/Auth/login",
        loginRequest);

    // Assert - Login
    Assert.Equal(
        HttpStatusCode.OK,
        loginResponse.StatusCode);

    var loginResult = await loginResponse.Content
        .ReadFromJsonAsync<LoginResponseDto>();

    Assert.NotNull(loginResult);
    Assert.False(string.IsNullOrWhiteSpace(loginResult.Token));

    // Send the request using the Customer token.
    _client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue(
            "Bearer",
            loginResult.Token);

    // Act - Attempt to create a category.
    var response = await _client.PostAsJsonAsync(
        "/api/Category",
        new { });

    // Assert - Customer should receive 403 Forbidden.
    Assert.Equal(
        HttpStatusCode.Forbidden,
        response.StatusCode);
  }
}
