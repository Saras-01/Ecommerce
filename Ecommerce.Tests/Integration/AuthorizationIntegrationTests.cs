using System.Net;
using System.Text;
using Ecommerce.API.Data;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Ecommerce.API.DTOs.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Ecommerce.Tests.Integration;

public class AuthorizationIntegrationTests
    : IClassFixture<EcommerceWebApplicationFactory>
{
  private readonly HttpClient _client;

  public AuthorizationIntegrationTests(
      EcommerceWebApplicationFactory factory)
  {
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
    var response = await _client.GetAsync("/api/Category");

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
  }

  [Fact]
  public async Task CreateCategory_WithoutToken_ReturnsUnauthorized()
  {
    var content = new StringContent(
        "{}",
        Encoding.UTF8,
        "application/json");

    var response = await _client.PostAsync(
        "/api/Category",
        content);

    Assert.Equal(
        HttpStatusCode.Unauthorized,
        response.StatusCode);
  }
  [Fact]
  public async Task CreateCategory_WithCustomerToken_ReturnsForbidden()
  {
    var email = $"customer{Guid.NewGuid():N}@example.com";

    // Register a customer.
    var registerRequest = new RegisterDto
    {
      Name = "Test Customer",
      Email = email,
      Password = "Test@12345",
      ConfirmPassword = "Test@12345"
    };

    var registerResponse = await _client.PostAsJsonAsync(
        "/api/Auth/register",
        registerRequest);

    Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);

    // Log in to obtain a JWT token.
    var loginRequest = new LoginDto
    {
      Email = email,
      Password = "Test@12345"
    };

    var loginResponse = await _client.PostAsJsonAsync(
        "/api/Auth/login",
        loginRequest);

    Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

    var loginResult = await loginResponse.Content
        .ReadFromJsonAsync<LoginResponseDto>();

    Assert.NotNull(loginResult);
    Assert.False(string.IsNullOrWhiteSpace(loginResult.Token));

    // Send the request using the Customer token.
    _client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", loginResult.Token);

    var response = await _client.PostAsJsonAsync(
        "/api/Category",
        new { });

    Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
  }
}
