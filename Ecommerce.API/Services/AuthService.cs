using Ecommerce.API.DTOs.Authentication;
using Ecommerce.API.Models;
using Ecommerce.API.Repositories.Interfaces;
using Ecommerce.API.Services.Interfaces;

namespace Ecommerce.API.Services;

public sealed class AuthService : IAuthService
{
  private readonly IUserRepository _userRepository;
  private readonly IPasswordHasher _passwordHasher;
  private readonly ITokenService _tokenService;

  public AuthService(
      IUserRepository userRepository,
      IPasswordHasher passwordHasher,
      ITokenService tokenService)
  {
    _userRepository = userRepository;
    _passwordHasher = passwordHasher;
    _tokenService = tokenService;
  }

  public async Task RegisterAsync(RegisterDto request)
  {
    var email = request.Email.Trim().ToLowerInvariant();

    // Check whether the email already exists
    var existingUser = await _userRepository.GetByEmailAsync(email);

    if (existingUser is not null)
    {
      throw new InvalidOperationException(
          "An account with this email already exists.");
    }

    // Create a new customer account
    var user = new User
    {
      Name = request.Name.Trim(),
      Email = email,
      PasswordHash = _passwordHasher.Hash(request.Password),
      Role = "Customer",
      IsActive = true,
      IsApproved = false
    };

    await _userRepository.CreateAsync(user);
  }

  public async Task<LoginResponseDto> LoginAsync(LoginDto request)
  {
    var email = request.Email.Trim().ToLowerInvariant();

    var user = await _userRepository.GetByEmailAsync(email);

    // Validate user credentials
    if (user is null ||
        !user.IsActive ||
        !_passwordHasher.Verify(user.PasswordHash, request.Password))
    {
      throw new UnauthorizedAccessException(
          "Invalid email or password.");
    }

    // Check admin approval
    if (user.Role == "Customer" && !user.IsApproved)
    {
      throw new UnauthorizedAccessException(
          "Your account is waiting for admin approval.");
    }

    // Generate JWT token only after approval
    return _tokenService.CreateToken(
        user.UserId.ToString(),
        user.Name,
        user.Email,
        user.Role);
  }
}
