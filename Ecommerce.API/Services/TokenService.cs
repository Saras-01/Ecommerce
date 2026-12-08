using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Ecommerce.API.DTOs.Authentication;
using Ecommerce.API.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace Ecommerce.API.Services;

public sealed class TokenService : ITokenService
{
  private readonly IConfiguration _configuration;

  public TokenService(IConfiguration configuration)
  {
    _configuration = configuration;
  }

  public LoginResponseDto CreateToken(
      string userId,
      string name,
      string email,
      string role)
  {
    var jwtSettings = _configuration.GetSection("Jwt");

    var issuer = jwtSettings["Issuer"]!;
    var audience = jwtSettings["Audience"]!;
    var secretKey = jwtSettings["SecretKey"]!;

    var expiryMinutes = Convert.ToDouble(
        jwtSettings["ExpiryMinutes"]);

    var key = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(secretKey));

    var credentials = new SigningCredentials(
        key,
        SecurityAlgorithms.HmacSha256);

    var expiry = DateTime.UtcNow.AddMinutes(expiryMinutes);

    var claims = new[]
    {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Name, name),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, role)
        };

    var token = new JwtSecurityToken(
        issuer: issuer,
        audience: audience,
        claims: claims,
        expires: expiry,
        signingCredentials: credentials
    );

    var tokenString = new JwtSecurityTokenHandler()
        .WriteToken(token);

    return new LoginResponseDto
    {
      Token = tokenString,
      Name = name,
      Email = email,
      Role = role,
      Expiry = expiry
    };
  }
}
