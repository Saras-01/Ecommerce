using Ecommerce.API.DTOs.Authentication;

namespace Ecommerce.API.Services.Interfaces;

public interface ITokenService
{
  LoginResponseDto CreateToken(
      string userId,
      string name,
      string email,
      string role);
}
