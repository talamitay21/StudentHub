using System.ComponentModel.DataAnnotations;
using StudentHub.Auth;
using StudentHub.Mediator.Commands;

namespace StudentHub.Endpoints.Auth.ResetPassword;

public sealed record ResetPasswordRequest
{
  [Required, StringLength(256)]
  public string Token { get; init; } = string.Empty;

  [Required, StringLength(100, MinimumLength = AdminBootstrap.MinimumPasswordLength)]
  public string NewPassword { get; init; } = string.Empty;

  public ResetPasswordCommand ToCommand() => new(Token, NewPassword);
}
