using Ecommerce.API.Services;
using Xunit;

namespace Ecommerce.Tests.Services;

public class PasswordHasherTests
{
  private readonly PasswordHasher _passwordHasher;

  public PasswordHasherTests()
  {
    _passwordHasher = new PasswordHasher();
  }

  // TEST 1: Generate Password Hash

  [Fact]
  public void Hash_ValidPassword_ReturnsHashedPassword()
  {
    // Arrange
    var password = "Password@123";

    // Act
    var result = _passwordHasher.Hash(password);

    // Assert
    Assert.NotNull(result);
    Assert.NotEmpty(result);
    Assert.NotEqual(password, result);
  }

  // TEST 2: Verify Correct Password

  [Fact]
  public void Verify_CorrectPassword_ReturnsTrue()
  {
    // Arrange
    var password = "Password@123";
    var hashedPassword = _passwordHasher.Hash(password);

    // Act
    var result = _passwordHasher.Verify(hashedPassword, password);

    // Assert
    Assert.True(result);
  }

  // TEST 3: Verify Incorrect Password

  [Fact]
  public void Verify_IncorrectPassword_ReturnsFalse()
  {
    // Arrange
    var password = "Password@123";
    var hashedPassword = _passwordHasher.Hash(password);

    // Act
    var result = _passwordHasher.Verify(
        hashedPassword,
        "WrongPassword@123");

    // Assert
    Assert.False(result);
  }

  // TEST 4: Same Password Generates Different Hashes

  [Fact]
  public void Hash_SamePassword_GeneratesDifferentHashes()
  {
    // Arrange
    var password = "Password@123";

    // Act
    var firstHash = _passwordHasher.Hash(password);
    var secondHash = _passwordHasher.Hash(password);

    // Assert
    Assert.NotEqual(firstHash, secondHash);
  }
}
