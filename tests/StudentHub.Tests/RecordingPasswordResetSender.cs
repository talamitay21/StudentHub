using StudentHub.Auth;

namespace StudentHub.Tests;

/// <summary>
/// Keeps the last reset token instead of logging it, so tests can complete the reset flow
/// </summary>
public sealed class RecordingPasswordResetSender : IPasswordResetSender
{
  private readonly List<(string Email, string Token)> sent = [];

  public IReadOnlyList<(string Email, string Token)> Sent => sent;

  public Task SendAsync(string email, string token, CancellationToken cancellationToken)
  {
    sent.Add((email, token));
    return Task.CompletedTask;
  }

  public string? LastTokenFor(string email) => sent.LastOrDefault(message => message.Email == email).Token;
}
