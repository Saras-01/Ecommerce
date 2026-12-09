using Ecommerce.API.DTOs.Authentication;
using Ecommerce.API.Models;
using Ecommerce.API.Repositories.Interfaces;
using Ecommerce.API.Services;
using Ecommerce.API.Services.Interfaces;
using Moq;
using Xunit;

namespace Ecommerce.Tests.Services;

public class AuthServiceTests
{
  private readonly Mock<IUserRepository> _userRepositoryMock;
  private readonly Mock<IPasswordHasher> _passwordHasherMock;
  private readonly Mock<ITokenService> _tokenServiceMock;
  private readonly AuthService _authService;

  public AuthServiceTests()
  {
    _userRepositoryMock = new Mock<IUserRepository>();
    _passwordHasherMock = new Mock<IPasswordHasher>();
    _tokenServiceMock = new Mock<ITokenService>();

    _authService = new AuthService(
        _userRepositoryMock.Object,
        _passwordHasherMock.Object,
        _tokenServiceMock.Object);
  }

  // TEST 1: Successful Registration

  [Fact]
  public async Task RegisterAsync_ValidUser_CreatesCustomer()
  {
    // Arrange
    var request = new RegisterDto
    {
      Name = "Test Customer",
      Email = "customer@gmail.com",
      Password = "Password@123",
      ConfirmPassword = "Password@123"
    };

    _userRepositoryMock
        .Setup(x => x.GetByEmailAsync("customer@gmail.com"))
        .ReturnsAsync((User?)null);

    _passwordHasherMock
        .Setup(x => x.Hash("Password@123"))
        .Returns("hashed_password");

    _userRepositoryMock
        .Setup(x => x.CreateAsync(It.IsAny<User>()))
        .ReturnsAsync((User user) => user);

    // Act
    await _authService.RegisterAsync(request);

    // Assert
    _userRepositoryMock.Verify(
        x => x.CreateAsync(It.Is<User>(u =>
            u.Name == "Test Customer" &&
            u.Email == "customer@gmail.com" &&
            u.PasswordHash == "hashed_password" &&
            u.Role == "Customer" &&
            u.IsActive)),
        Times.Once);
  }

  // TEST 2: Duplicate Email Registration

  [Fact]
  public async Task RegisterAsync_DuplicateEmail_ThrowsException()
  {
    // Arrange
    var request = new RegisterDto
    {
      Name = "Test Customer",
      Email = "customer@gmail.com",
      Password = "Password@123",
      ConfirmPassword = "Password@123"
    };

    var existingUser = new User
    {
      UserId = 1,
      Name = "Existing Customer",
      Email = "customer@gmail.com",
      PasswordHash = "existing_hash",
      Role = "Customer",
      IsActive = true
    };

    _userRepositoryMock
        .Setup(x => x.GetByEmailAsync("customer@gmail.com"))
        .ReturnsAsync(existingUser);

    // Act & Assert
    await Assert.ThrowsAsync<InvalidOperationException>(
        () => _authService.RegisterAsync(request));

    _userRepositoryMock.Verify(
        x => x.CreateAsync(It.IsAny<User>()),
        Times.Never);
  }

  // TEST 3: Successful Login

  [Fact]
  public async Task LoginAsync_ValidCredentials_ReturnsLoginResponse()
  {
    // Arrange
    var request = new LoginDto
    {
      Email = "customer@gmail.com",
      Password = "Password@123"
    };

    var user = new User
    {
      UserId = 1,
      Name = "Test Customer",
      Email = "customer@gmail.com",
      PasswordHash = "hashed_password",
      Role = "Customer",
      IsActive = true,
      IsApproved = true
    };

    var expectedResponse = new LoginResponseDto
    {
      Token = "sample_jwt_token",
      Name = "Test Customer",
      Email = "customer@gmail.com",
      Role = "Customer"
    };

    _userRepositoryMock
        .Setup(x => x.GetByEmailAsync("customer@gmail.com"))
        .ReturnsAsync(user);

    _passwordHasherMock
        .Setup(x => x.Verify("hashed_password", "Password@123"))
        .Returns(true);

    _tokenServiceMock
        .Setup(x => x.CreateToken(
            "1",
            "Test Customer",
            "customer@gmail.com",
            "Customer"))
        .Returns(expectedResponse);

    // Act
    var result = await _authService.LoginAsync(request);

    // Assert
    Assert.NotNull(result);
    Assert.Equal("sample_jwt_token", result.Token);
    Assert.Equal("Customer", result.Role);
    Assert.Equal("Test Customer", result.Name);
    Assert.Equal("customer@gmail.com", result.Email);
  }

  // TEST 4: Invalid Password

  [Fact]
  public async Task LoginAsync_InvalidPassword_ThrowsUnauthorizedAccessException()
  {
    // Arrange
    var request = new LoginDto
    {
      Email = "customer@gmail.com",
      Password = "WrongPassword@123"
    };

    var user = new User
    {
      UserId = 1,
      Name = "Test Customer",
      Email = "customer@gmail.com",
      PasswordHash = "hashed_password",
      Role = "Customer",
      IsActive = true
    };

    _userRepositoryMock
        .Setup(x => x.GetByEmailAsync("customer@gmail.com"))
        .ReturnsAsync(user);

    _passwordHasherMock
        .Setup(x => x.Verify(
            "hashed_password",
            "WrongPassword@123"))
        .Returns(false);

    // Act & Assert
    await Assert.ThrowsAsync<UnauthorizedAccessException>(
        () => _authService.LoginAsync(request));

    _tokenServiceMock.Verify(
        x => x.CreateToken(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<string>()),
        Times.Never);
  }

  // TEST 5: User Not Found

  [Fact]
  public async Task LoginAsync_UserNotFound_ThrowsUnauthorizedAccessException()
  {
    // Arrange
    var request = new LoginDto
    {
      Email = "unknown@gmail.com",
      Password = "Password@123"
    };

    _userRepositoryMock
        .Setup(x => x.GetByEmailAsync("unknown@gmail.com"))
        .ReturnsAsync((User?)null);

    // Act & Assert
    await Assert.ThrowsAsync<UnauthorizedAccessException>(
        () => _authService.LoginAsync(request));

    _passwordHasherMock.Verify(
        x => x.Verify(
            It.IsAny<string>(),
            It.IsAny<string>()),
        Times.Never);

    _tokenServiceMock.Verify(
        x => x.CreateToken(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<string>()),
        Times.Never);
  }

  // TEST 6: Inactive User

  [Fact]
  public async Task LoginAsync_InactiveUser_ThrowsUnauthorizedAccessException()
  {
    // Arrange
    var request = new LoginDto
    {
      Email = "customer@gmail.com",
      Password = "Password@123"
    };

    var inactiveUser = new User
    {
      UserId = 1,
      Name = "Test Customer",
      Email = "customer@gmail.com",
      PasswordHash = "hashed_password",
      Role = "Customer",
      IsActive = false
    };

    _userRepositoryMock
        .Setup(x => x.GetByEmailAsync("customer@gmail.com"))
        .ReturnsAsync(inactiveUser);

    // Act & Assert
    await Assert.ThrowsAsync<UnauthorizedAccessException>(
        () => _authService.LoginAsync(request));

    _passwordHasherMock.Verify(
        x => x.Verify(
            It.IsAny<string>(),
            It.IsAny<string>()),
        Times.Never);

    _tokenServiceMock.Verify(
        x => x.CreateToken(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<string>()),
        Times.Never);
  }
}
