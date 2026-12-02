using System.ComponentModel.DataAnnotations;
using StudentHub.Mediator.Commands;

namespace StudentHub.Endpoints.Enrollments.Enroll;

public sealed record EnrollRequest
{
  [Range(1, int.MaxValue)]
  public int StudentId { get; init; }

  [Range(1, int.MaxValue)]
  public int CourseId { get; init; }

  public EnrollStudentCommand ToCommand() => new(StudentId, CourseId);
}
