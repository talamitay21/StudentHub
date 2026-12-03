using System.ComponentModel.DataAnnotations;
using StudentHub.Mediator.Commands;

namespace StudentHub.Endpoints.Auth.ForgotPassword;

public sealed record ForgotPasswordRequest
{
  [Required, EmailAddress, StringLength(256)]
  public string Email { get; init; } = string.Empty;

  public RequestPasswordResetCommand ToCommand() => new(Email);
}
