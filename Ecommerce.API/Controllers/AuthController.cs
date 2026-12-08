using Ecommerce.API.DTOs.Authentication;
using Ecommerce.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
  private readonly IAuthService _authService;

  public AuthController(IAuthService authService)
  {
    _authService = authService;
  }

  [HttpPost("register")]
  [AllowAnonymous]
  public async Task<IActionResult> Register(RegisterDto request)
  {
    try
    {
      await _authService.RegisterAsync(request);

      return Ok(new
      {
        Message = "User registered successfully."
      });
    }
    catch (InvalidOperationException ex)
    {
      return Conflict(new { Message = ex.Message });
    }
  }

  [HttpPost("login")]
  [AllowAnonymous]
  public async Task<IActionResult> Login(LoginDto request)
  {
    try
    {
      var response = await _authService.LoginAsync(request);

      return Ok(response);
    }
    catch (UnauthorizedAccessException ex)
    {
      return Unauthorized(new { Message = ex.Message });
    }
  }
}
