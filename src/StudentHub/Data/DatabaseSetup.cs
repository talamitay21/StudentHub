using StudentHub.Auth;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Data;

public static class DatabaseSetup
{
  /// <summary>
  /// Returns the SQL Server connection string, or fails fast when it is missing
  /// </summary>
  public static string ResolveConnectionString(string? connectionString)
  {
    if (string.IsNullOrWhiteSpace(connectionString))
    {
      throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
    }
    return connectionString;
  }

  /// <summary>
  /// Applies pending migrations, seeds the demo students and demo accounts, and creates the first administrator
  /// from the Bootstrap configuration when none exists
  /// </summary>
  public static async Task MigrateAndSeedDatabaseAsync(this WebApplication app)
  {
    await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
    DataContext context = scope.ServiceProvider.GetRequiredService<DataContext>();
    await context.Database.MigrateAsync();
    await DataSeeder.SeedAsync(context);
    // Demo accounts with known passwords are created only for local development
    if (app.Environment.IsDevelopment())
    {
      await DataSeeder.SeedDemoUsersAsync(context);
    }

    IConfiguration configuration = app.Configuration;
    BootstrapResult result = await AdminBootstrap.EnsureAdminAsync(
      context,
      configuration["Bootstrap:AdminEmail"],
      configuration["Bootstrap:AdminPassword"],
      configuration["Bootstrap:AdminFullName"]);

    if (result == BootstrapResult.Created)
    {
      app.Logger.LogInformation("Created the first administrator from the Bootstrap configuration.");
    }
    else if (result == BootstrapResult.NotConfigured && !app.Environment.IsDevelopment())
    {
      app.Logger.LogWarning("No administrator exists. Set Bootstrap__AdminEmail and Bootstrap__AdminPassword to create one on startup.");
    }
  }
}
