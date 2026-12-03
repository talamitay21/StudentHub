using StudentHub.Data;
using StudentHub.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Auth;

public enum BootstrapResult
{
  /// <summary>An administrator already exists; nothing to do</summary>
  AlreadyExists,
  /// <summary>The first administrator was created from configuration</summary>
  Created,
  /// <summary>No administrator exists and no credentials were configured</summary>
  NotConfigured
}

/// <summary>
/// Creates the first administrator when the database has none. The credentials come from configuration
/// (Bootstrap:AdminEmail and Bootstrap:AdminPassword, usually set as environment variables), never from source control.
/// </summary>
public static class AdminBootstrap
{
  public const int MinimumPasswordLength = 12;

  public static async Task<BootstrapResult> EnsureAdminAsync(DataContext context, string? email, string? password, string? fullName, CancellationToken cancellationToken = default)
  {
    if (await context.Users.AnyAsync(user => user.Role == UserRole.Admin, cancellationToken))
    {
      return BootstrapResult.AlreadyExists;
    }

    if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
    {
      return BootstrapResult.NotConfigured;
    }

    if (password.Length < MinimumPasswordLength)
    {
      throw new InvalidOperationException($"Bootstrap:AdminPassword must be at least {MinimumPasswordLength} characters.");
    }

    context.Users.Add(new User
    {
      Email = email.Trim(),
      FullName = string.IsNullOrWhiteSpace(fullName) ? "Administrator" : fullName.Trim(),
      Role = UserRole.Admin,
      PasswordHash = PasswordHashing.Hash(password)
    });
    await context.SaveChangesAsync(cancellationToken);
    return BootstrapResult.Created;
  }
}
