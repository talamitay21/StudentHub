using System.Security.Cryptography;
using System.Text;

namespace StudentHub.Auth;

/// <summary>
/// Delivers a password reset link to the user. Replace the implementation registered in Program.cs with an email sender.
/// </summary>
public interface IPasswordResetSender
{
  Task SendAsync(string email, string token, CancellationToken cancellationToken);
}

/// <summary>
/// Development only: writes the reset link to the log so the flow can be tried locally.
/// </summary>
public sealed class LoggingPasswordResetSender(IConfiguration configuration, ILogger<LoggingPasswordResetSender> logger) : IPasswordResetSender
{
  public Task SendAsync(string email, string token, CancellationToken cancellationToken)
  {
    string baseUrl = configuration["PasswordReset:AppBaseUrl"] ?? "http://localhost:4200";
    logger.LogWarning("Development password reset for {Email}: {Link}", email, $"{baseUrl.TrimEnd('/')}/reset-password?token={token}");
    return Task.CompletedTask;
  }
}

/// <summary>
/// Used outside Development until an email sender exists. It records that a reset was requested but never logs the token.
/// </summary>
public sealed class UndeliveredPasswordResetSender(ILogger<UndeliveredPasswordResetSender> logger) : IPasswordResetSender
{
  public Task SendAsync(string email, string token, CancellationToken cancellationToken)
  {
    logger.LogWarning("A password reset was requested, but no email sender is configured, so no message was sent.");
    return Task.CompletedTask;
  }
}

public static class ResetTokens
{
  public static string Create()
  {
    byte[] bytes = RandomNumberGenerator.GetBytes(32);
    return Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_').TrimEnd('=');
  }

  public static string Hash(string token) =>
    Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token))).ToLowerInvariant();
}
