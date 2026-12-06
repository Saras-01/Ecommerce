using Ecommerce.API.Data;
using Microsoft.EntityFrameworkCore;

using Ecommerce.API.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Tests.Data;

public class ApplicationDbContextTests
{
    [Fact]
    public void ApplicationDbContext_ShouldBeCreatedSuccessfully()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        // Act
        using var context = new ApplicationDbContext(options);

        // Assert
        Assert.NotNull(context);
    }
}