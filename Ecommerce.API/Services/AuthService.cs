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
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _logger = logger;
    }

    public async Task RegisterAsync(RegisterDto request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var existingUser = await _userRepository.GetByEmailAsync(email);

        if (existingUser is not null)
        {
            _logger.LogWarning(
                "Registration failed because the account already exists.");

            throw new InvalidOperationException(
                "An account with this email already exists.");
        }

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

        _logger.LogInformation(
            "Customer registration completed successfully. UserId: {UserId}",
            user.UserId);
    }

    public async Task<LoginResponseDto> LoginAsync(LoginDto request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _userRepository.GetByEmailAsync(email);

        if (user is null ||
            !user.IsActive ||
            !_passwordHasher.Verify(user.PasswordHash, request.Password))
        {
            _logger.LogWarning(
                "Login failed due to invalid credentials.");

            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        if (user.Role == "Customer" && !user.IsApproved)
        {
            _logger.LogWarning(
                "Login denied because customer approval is pending. UserId: {UserId}",
                user.UserId);

            throw new UnauthorizedAccessException(
                "Your account is waiting for admin approval.");
        }

        _logger.LogInformation(
            "User login successful. UserId: {UserId}, Role: {Role}",
            user.UserId,
            user.Role);

        return _tokenService.CreateToken(
            user.UserId.ToString(),
            user.Name,
            user.Email,
            user.Role);
    }
}