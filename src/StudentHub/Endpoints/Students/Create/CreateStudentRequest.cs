using System.ComponentModel.DataAnnotations;
using StudentHub.Mediator.Commands;

namespace StudentHub.Endpoints.Students.Create;

public sealed record CreateStudentRequest
{
  [Required, MinLength(2), StringLength(100)]
  public string Name { get; init; } = string.Empty;

  public string? Address { get; init; }

  [Required, EmailAddress]
  public string Email { get; init; } = string.Empty;

  public DateTime? DateOfBirth { get; init; }

  public bool Active { get; init; } = true;

  public CreateStudentCommand ToCommand() => new(Name, Address, Email, DateOfBirth, Active);
}
