using System.ComponentModel.DataAnnotations;
using StudentHub.Mediator.Commands;

namespace StudentHub.Endpoints.Courses.Update;

public sealed record UpdateCourseRequest
{
  [Range(1, int.MaxValue)]
  public int Id { get; init; }

  [Required, StringLength(20)]
  public string Code { get; init; } = string.Empty;

  [Required, StringLength(200)]
  public string Title { get; init; } = string.Empty;

  [StringLength(2000)]
  public string? Description { get; init; }

  public int? TeacherId { get; init; }

  [Range(1, 10000)]
  public int Capacity { get; init; } = 30;

  public UpdateCourseCommand ToCommand() => new(Id, Code, Title, Description, TeacherId, Capacity);
}
