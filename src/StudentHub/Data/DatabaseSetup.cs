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
  /// Applies pending migrations and seeds the demo students and demo accounts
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
  }
}
