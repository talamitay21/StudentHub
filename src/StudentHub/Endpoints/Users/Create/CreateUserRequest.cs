using System.ComponentModel.DataAnnotations;
using StudentHub.Mediator.Commands;
using StudentHub.Models;

namespace StudentHub.Endpoints.Users.Create;

public sealed record CreateUserRequest
{
  [Required, EmailAddress, StringLength(256)]
  public string Email { get; init; } = string.Empty;

  [Required, StringLength(100, MinimumLength = 2)]
  public string FullName { get; init; } = string.Empty;

  public UserRole Role { get; init; } = UserRole.Student;

  [Required, StringLength(100, MinimumLength = 8)]
  public string Password { get; init; } = string.Empty;

  public CreateUserCommand ToCommand() => new(Email, FullName, Role, Password);
}
