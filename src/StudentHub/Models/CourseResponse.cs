using System.Linq.Expressions;

namespace StudentHub.Models;

/// <summary>
/// Course as returned by the API (read model), including the current number of enrolled students
/// </summary>
public sealed record CourseResponse(int Id, string Code, string Title, string? Description, int? TeacherId, int Capacity, int EnrolledCount)
{
  public static Expression<Func<Course, CourseResponse>> Projection { get; } =
    course => new CourseResponse(course.Id, course.Code, course.Title, course.Description, course.TeacherId, course.Capacity,
      course.Enrollments.Count());
}
