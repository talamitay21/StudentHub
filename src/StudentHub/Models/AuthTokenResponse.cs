namespace StudentHub.Models;

/// <summary>
/// Result of a successful sign-in
/// </summary>
public sealed record AuthTokenResponse(string AccessToken, string TokenType, int ExpiresInSeconds, UserResponse User);
