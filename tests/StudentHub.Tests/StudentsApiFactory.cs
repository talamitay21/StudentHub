using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace StudentHub.Tests;

/// <summary>
/// Runs the real API in memory on its own temporary SQLite database, which is migrated and seeded at startup
/// </summary>
public sealed class StudentsApiFactory : WebApplicationFactory<Program>
{
  private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"cqrs-minimalapi-tests-{Guid.NewGuid():N}.db");

  protected override void ConfigureWebHost(IWebHostBuilder builder) =>
    builder.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={_databasePath}");

  public override async ValueTask DisposeAsync()
  {
    await base.DisposeAsync();
    SqliteConnection.ClearAllPools();
    foreach (string suffix in new[] { "", "-shm", "-wal" })
    {
      File.Delete(_databasePath + suffix);
    }
  }
}
