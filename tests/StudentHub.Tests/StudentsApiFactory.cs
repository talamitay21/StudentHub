using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;

namespace StudentHub.Tests;

/// <summary>
/// Runs the real API against its own SQL SqlServerAddress database, which is created, migrated and seeded at startup
/// and dropped when the test class finishes. The server comes from STUDENTHUB_TEST_SERVER (default: local Docker container).
/// </summary>
public sealed class StudentsApiFactory : WebApplicationFactory<Program>
{
  private static readonly string SqlServerAddress = Environment.GetEnvironmentVariable("STUDENTHUB_TEST_SERVER") ?? "localhost,1433";
  private static readonly string SqlPassword = Environment.GetEnvironmentVariable("STUDENTHUB_TEST_PASSWORD") ?? "StudentHub!Dev2026";

  public string DatabaseName { get; } = $"StudentHub_Test_{Guid.NewGuid():N}";

  public string ConnectionString =>
    $"Server={SqlServerAddress};Database={DatabaseName};User Id=sa;Password={SqlPassword};TrustServerCertificate=True;Encrypt=False";

  protected override void ConfigureWebHost(IWebHostBuilder builder) =>
    builder.UseSetting("ConnectionStrings:DefaultConnection", ConnectionString);

  public override async ValueTask DisposeAsync()
  {
    await base.DisposeAsync();
    await using SqlConnection master = new($"Server={SqlServerAddress};User Id=sa;Password={SqlPassword};TrustServerCertificate=True;Encrypt=False");
    await master.OpenAsync();
    await using SqlCommand drop = new(
      $"IF DB_ID(N'{DatabaseName}') IS NOT NULL BEGIN ALTER DATABASE [{DatabaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{DatabaseName}]; END",
      master);
    await drop.ExecuteNonQueryAsync();
  }
}
