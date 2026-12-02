using System.Linq.Expressions;

namespace StudentHub.Models;

/// <summary>
/// Student as returned by the API (read model)
/// </summary>
public sealed record StudentResponse(int Id, string Name, string? Address, string Email, DateTime? DateOfBirth, bool? Active)
{
  /// <summary>
  /// Projection used by the queries, so EF Core selects only these columns and tracks nothing
  /// </summary>
  public static Expression<Func<Student, StudentResponse>> Projection { get; } =
    student => new StudentResponse(student.Id, student.Name, student.Address, student.Email, student.DateOfBirth, student.Active);

  public static StudentResponse From(Student student) =>
    new(student.Id, student.Name, student.Address, student.Email, student.DateOfBirth, student.Active);
}
