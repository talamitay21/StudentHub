using System.ComponentModel.DataAnnotations;
using StudentHub.Mediator.Commands;

namespace StudentHub.Endpoints.Auth.Login;

public sealed record LoginRequest
{
  [Required, EmailAddress, StringLength(256)]
  public string Email { get; init; } = string.Empty;

  [Required, StringLength(100)]
  public string Password { get; init; } = string.Empty;

  public LoginCommand ToCommand() => new(Email, Password);
}
