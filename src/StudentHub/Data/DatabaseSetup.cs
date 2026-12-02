using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Data;

public static class DatabaseSetup
{
  /// <summary>
  /// Makes a relative SQLite file path absolute (against the content root) and creates its folder,
  /// so the database ends up in the same place whatever the current directory is
  /// </summary>
  public static string ResolveSqliteConnectionString(string? connectionString, string contentRootPath)
  {
    if (string.IsNullOrWhiteSpace(connectionString))
    {
      throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
    }

    SqliteConnectionStringBuilder builder = new(connectionString);
    if (builder.Mode != SqliteOpenMode.Memory && builder.DataSource is not ("" or ":memory:"))
    {
      builder.DataSource = Path.GetFullPath(builder.DataSource, contentRootPath);
      Directory.CreateDirectory(Path.GetDirectoryName(builder.DataSource)!);
    }
    return builder.ToString();
  }

  /// <summary>
  /// Applies pending migrations and seeds the demo dataset into an empty database
  /// </summary>
  public static async Task MigrateAndSeedDatabaseAsync(this WebApplication app)
  {
    await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
    DataContext context = scope.ServiceProvider.GetRequiredService<DataContext>();
    await context.Database.MigrateAsync();
    await DataSeeder.SeedAsync(context);
  }
}
