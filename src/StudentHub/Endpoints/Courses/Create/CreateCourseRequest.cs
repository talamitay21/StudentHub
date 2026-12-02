using System.ComponentModel.DataAnnotations;
using StudentHub.Mediator.Commands;

namespace StudentHub.Endpoints.Courses.Create;

public sealed record CreateCourseRequest
{
  [Required, StringLength(20)]
  public string Code { get; init; } = string.Empty;

  [Required, StringLength(200)]
  public string Title { get; init; } = string.Empty;

  [StringLength(2000)]
  public string? Description { get; init; }

  public int? TeacherId { get; init; }

  [Range(1, 10000)]
  public int Capacity { get; init; } = 30;

  public CreateCourseCommand ToCommand() => new(Code, Title, Description, TeacherId, Capacity);
}
