using System.Net.Http.Headers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudentHub.Auth;
using StudentHub.Data;
using StudentHub.Models;

namespace StudentHub.Tests;

/// <summary>
/// Runs the real API against its own SQL Server database, which is created, migrated and seeded at startup
/// and dropped when the test class finishes. The server comes from STUDENTHUB_TEST_SERVER (default: local Docker container).
/// </summary>
public sealed class StudentsApiFactory : WebApplicationFactory<Program>
{
  private static readonly string SqlServerAddress = Environment.GetEnvironmentVariable("STUDENTHUB_TEST_SERVER") ?? "localhost,1433";
  private static readonly string SqlPassword = Environment.GetEnvironmentVariable("STUDENTHUB_TEST_PASSWORD") ?? "StudentHub!Dev2026";

  public string DatabaseName { get; } = $"StudentHub_Test_{Guid.NewGuid():N}";

  public string ConnectionString =>
    $"Server={SqlServerAddress};Database={DatabaseName};User Id=sa;Password={SqlPassword};TrustServerCertificate=True;Encrypt=False";

  // Points the app's DbContext at this factory's own database (registered after the app's own registrations)
  protected override void ConfigureWebHost(IWebHostBuilder builder) =>
    builder.ConfigureTestServices(services =>
    {
      services.RemoveAll<DbContextOptions<DataContext>>();
      services.AddDbContext<DataContext>(options => options.UseSqlServer(ConnectionString, sql => sql.CommandTimeout(60)));

      // Reset links are captured for the tests instead of being logged
      services.RemoveAll<IPasswordResetSender>();
      services.AddSingleton<RecordingPasswordResetSender>();
      services.AddSingleton<IPasswordResetSender>(provider => provider.GetRequiredService<RecordingPasswordResetSender>());
    });

  /// <summary>
  /// Client that sends a bearer token for the seeded demo account of the given role, or no token when role is null
  /// </summary>
  public HttpClient CreateClientAs(UserRole? role)
  {
    HttpClient client = CreateClient();
    if (role is { } tokenRole)
    {
      using IServiceScope scope = Services.CreateScope();
      DataContext context = scope.ServiceProvider.GetRequiredService<DataContext>();
      string email = DataSeeder.DemoUsers.Single(user => user.Role == tokenRole).Email;
      User user = context.Users.Single(candidate => candidate.Email == email);
      (string token, _) = scope.ServiceProvider.GetRequiredService<TokenService>().CreateToken(user);
      client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }
    return client;
  }

  /// <summary>Id of the seeded demo account for the given role</summary>
  public int DemoUserId(UserRole role)
  {
    using IServiceScope scope = Services.CreateScope();
    DataContext context = scope.ServiceProvider.GetRequiredService<DataContext>();
    string email = DataSeeder.DemoUsers.Single(user => user.Role == role).Email;
    return context.Users.Single(user => user.Email == email).Id;
  }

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
