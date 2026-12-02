using System.ComponentModel.DataAnnotations;
using StudentHub.Mediator.Commands;

namespace StudentHub.Endpoints.Students.Update;

public sealed record UpdateStudentRequest
{
  [Range(1, int.MaxValue)]
  public int Id { get; init; }

  [Required, MinLength(2), StringLength(100)]
  public string Name { get; init; } = string.Empty;

  public string? Address { get; init; }

  [Required, EmailAddress]
  public string Email { get; init; } = string.Empty;

  public DateTime? DateOfBirth { get; init; }

  public bool Active { get; init; } = true;

  public UpdateStudentCommand ToCommand() => new(Id, Name, Address, Email, DateOfBirth, Active);
}
