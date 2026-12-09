
using System.Net;
using System.Net.Http.Json;
using Ecommerce.API.Data;
using Ecommerce.API.DTOs.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Ecommerce.Tests.Integration;

public class AuthenticationIntegrationTests
    : IClassFixture<EcommerceWebApplicationFactory>
{
  private readonly HttpClient _client;
  private readonly EcommerceWebApplicationFactory _factory;

  public AuthenticationIntegrationTests(
      EcommerceWebApplicationFactory factory)
  {
    _factory = factory;
    _client = factory.CreateClient();

    // Create the SQLite database schema.
    using var scope = factory.Services.CreateScope();

    var dbContext =
        scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    dbContext.Database.EnsureCreated();
  }

  [Fact]
  public async Task Register_ValidUser_ReturnsOk()
  {
    // Arrange
    var registerRequest = new RegisterDto
    {
      Name = "Test Customer",
      Email = $"customer{Guid.NewGuid():N}@example.com",
      Password = "Test@12345",
      ConfirmPassword = "Test@12345"
    };

    // Act
    var response = await _client.PostAsJsonAsync(
        "/api/Auth/register",
        registerRequest);

    // Assert
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
  }

  [Fact]
  public async Task Register_ThenLogin_ValidCredentials_ReturnsJwtToken()
  {
    // Arrange
    var email = $"customer{Guid.NewGuid():N}@example.com";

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
    Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);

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
    Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

    var result = await loginResponse.Content
        .ReadFromJsonAsync<LoginResponseDto>();

    Assert.NotNull(result);
    Assert.False(string.IsNullOrWhiteSpace(result.Token));
    Assert.Equal("Customer", result.Role);
    Assert.Equal(email, result.Email);
  }
}
