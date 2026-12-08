using Ecommerce.API.DTOs.Authentication;

namespace Ecommerce.API.Services.Interfaces;

public interface IAuthService
{
  Task RegisterAsync(RegisterDto request);

  Task<LoginResponseDto> LoginAsync(LoginDto request);
}
