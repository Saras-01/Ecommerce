using Ecommerce.API.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Ecommerce.Tests.Integration;

public class EcommerceWebApplicationFactory
    : WebApplicationFactory<Program>
{
  private readonly SqliteConnection _connection;

  public EcommerceWebApplicationFactory()
  {
    _connection = new SqliteConnection("Data Source=:memory:");
    _connection.Open();
  }

  protected override void ConfigureWebHost(IWebHostBuilder builder)
  {
    builder.ConfigureServices(services =>
    {
      // Remove the original SQL Server database configuration.
      services.RemoveAll<ApplicationDbContext>();
      services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
      services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();

      // Register SQLite as the only database provider for testing.
      services.AddDbContext<ApplicationDbContext>(options =>
      {
        options.UseSqlite(_connection);
      });
    });
  }

  protected override void Dispose(bool disposing)
  {
    base.Dispose(disposing);

    if (disposing)
    {
      _connection.Dispose();
    }
  }
}
