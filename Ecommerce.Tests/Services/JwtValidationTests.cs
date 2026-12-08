using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace Ecommerce.Tests.Services;

public class JwtValidationTests
{
  private const string Issuer = "EcommerceAPI";
  private const string Audience = "EcommerceClient";

  private const string SecretKey =
      "Ecommerce_Authentication_Secret_Key_2026_123456";

  private const string WrongSecretKey =
      "Another_Different_Secret_Key_2026_987654";

  private readonly JwtSecurityTokenHandler _handler = new();

  // Test 1: Valid JWT token should be accepted.
  [Fact]
  public void ValidateToken_ValidToken_ReturnsValidToken()
  {
    // Arrange
    var token = CreateToken(SecretKey);

    var validationParameters =
        GetValidationParameters(SecretKey);

    // Act
    var principal = _handler.ValidateToken(
        token,
        validationParameters,
        out var validatedToken);

    // Assert
    Assert.NotNull(principal);
    Assert.NotNull(validatedToken);
    Assert.Equal(
        "customer@example.com",
        principal.FindFirst(ClaimTypes.Email)?.Value);
  }

  // Test 2: Tampered JWT token should be rejected.
  [Fact]
  public void ValidateToken_TamperedToken_ThrowsException()
  {
    // Arrange
    var token = CreateToken(SecretKey);

    var parts = token.Split('.');

    var signature = parts[2];

    var replacement =
        signature[^1] == 'A' ? 'B' : 'A';

    parts[2] =
        signature[..^1] + replacement;

    var tamperedToken = string.Join(".", parts);

    var validationParameters =
        GetValidationParameters(SecretKey);

    // Act and Assert
    Assert.ThrowsAny<SecurityTokenException>(() =>
        _handler.ValidateToken(
            tamperedToken,
            validationParameters,
            out _));
  }

  // Test 3: Expired JWT token should be rejected.
  [Fact]
  public void ValidateToken_ExpiredToken_ThrowsException()
  {
    // Arrange
    var token = CreateToken(
        SecretKey,
        DateTime.UtcNow.AddMinutes(-10));

    var validationParameters =
        GetValidationParameters(SecretKey);

    // Act and Assert
    Assert.Throws<SecurityTokenExpiredException>(() =>
        _handler.ValidateToken(
            token,
            validationParameters,
            out _));
  }

  // Test 4: Token signed with a different key should be rejected.
  [Fact]
  public void ValidateToken_WrongSigningKey_ThrowsException()
  {
    // Arrange
    var token = CreateToken(SecretKey);

    var validationParameters =
        GetValidationParameters(WrongSecretKey);

    // Act and Assert
    Assert.Throws<SecurityTokenSignatureKeyNotFoundException>(() =>
        _handler.ValidateToken(
            token,
            validationParameters,
            out _));
  }

  // Helper method to generate JWT tokens.
  private static string CreateToken(
      string signingKey,
      DateTime? expiry = null)
  {
    var key = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(signingKey));

    var credentials = new SigningCredentials(
        key,
        SecurityAlgorithms.HmacSha256);

    var claims = new[]
    {
            new Claim(ClaimTypes.NameIdentifier, "1"),
            new Claim(ClaimTypes.Name, "Test Customer"),
            new Claim(
                ClaimTypes.Email,
                "customer@example.com"),
            new Claim(ClaimTypes.Role, "Customer")
        };

    var token = new JwtSecurityToken(
        issuer: Issuer,
        audience: Audience,
        claims: claims,
        expires: expiry ?? DateTime.UtcNow.AddMinutes(60),
        signingCredentials: credentials);

    return new JwtSecurityTokenHandler()
        .WriteToken(token);
  }

  // Helper method for JWT validation configuration.
  private static TokenValidationParameters GetValidationParameters(
      string signingKey)
  {
    return new TokenValidationParameters
    {
      ValidateIssuer = true,
      ValidIssuer = Issuer,

      ValidateAudience = true,
      ValidAudience = Audience,

      ValidateLifetime = true,

      ValidateIssuerSigningKey = true,

      IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(signingKey)),

      ClockSkew = TimeSpan.Zero
    };
  }
}
