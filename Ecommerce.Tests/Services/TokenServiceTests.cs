using Ecommerce.API.Services;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Xunit;

namespace Ecommerce.Tests.Services;

public class TokenServiceTests
{
  private readonly TokenService _tokenService;

  public TokenServiceTests()
  {
    var settings = new Dictionary<string, string?>
        {
            { "Jwt:Issuer", "EcommerceAPI" },
            { "Jwt:Audience", "EcommerceClient" },
            { "Jwt:SecretKey", "Ecommerce_Authentication_Secret_Key_2026_123456" },
            { "Jwt:ExpiryMinutes", "60" }
        };

    IConfiguration configuration = new ConfigurationBuilder()
        .AddInMemoryCollection(settings)
        .Build();

    _tokenService = new TokenService(configuration);
  }

  [Fact]
  public void CreateToken_ValidUser_ReturnsJwtToken()
  {
    // Arrange & Act
    var result = _tokenService.CreateToken(
        "1",
        "Test Customer",
        "customer@gmail.com",
        "Customer");

    // Assert
    Assert.NotNull(result);
    Assert.False(string.IsNullOrEmpty(result.Token));
  }

  [Fact]
  public void CreateToken_ValidUser_ContainsCorrectUserId()
  {
    // Act
    var result = _tokenService.CreateToken(
        "1",
        "Test Customer",
        "customer@gmail.com",
        "Customer");

    var handler = new JwtSecurityTokenHandler();
    var token = handler.ReadJwtToken(result.Token);

    // Assert
    Assert.Equal(
        "1",
        token.Claims.First(x =>
            x.Type == ClaimTypes.NameIdentifier).Value);
  }

  [Fact]
  public void CreateToken_ValidUser_ContainsCorrectEmail()
  {
    // Act
    var result = _tokenService.CreateToken(
        "1",
        "Test Customer",
        "customer@gmail.com",
        "Customer");

    var token = new JwtSecurityTokenHandler()
        .ReadJwtToken(result.Token);

    // Assert
    Assert.Equal(
        "customer@gmail.com",
        token.Claims.First(x =>
            x.Type == ClaimTypes.Email).Value);
  }

  [Fact]
  public void CreateToken_ValidUser_ContainsCorrectRole()
  {
    // Act
    var result = _tokenService.CreateToken(
        "1",
        "Test Customer",
        "customer@gmail.com",
        "Admin");

    var token = new JwtSecurityTokenHandler()
        .ReadJwtToken(result.Token);

    // Assert
    Assert.Equal(
        "Admin",
        token.Claims.First(x =>
            x.Type == ClaimTypes.Role).Value);
  }

  [Fact]
  public void CreateToken_ValidUser_ReturnsCorrectExpiry()
  {
    // Act
    var beforeCreation = DateTime.UtcNow;

    var result = _tokenService.CreateToken(
        "1",
        "Test Customer",
        "customer@gmail.com",
        "Customer");

    var afterCreation = DateTime.UtcNow;

    // Assert
    Assert.True(result.Expiry >= beforeCreation.AddMinutes(60));
    Assert.True(result.Expiry <= afterCreation.AddMinutes(60));
  }
}
