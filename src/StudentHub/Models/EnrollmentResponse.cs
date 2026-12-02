using System.Linq.Expressions;

namespace StudentHub.Models;

/// <summary>
/// Enrollment as returned by the API (read model), with the student and course details
/// </summary>
public sealed record EnrollmentResponse(int Id, int StudentId, string StudentName, int CourseId, string CourseCode, DateTime EnrolledOn)
{
  public static Expression<Func<Enrollment, EnrollmentResponse>> Projection { get; } =
    enrollment => new EnrollmentResponse(enrollment.Id, enrollment.StudentId, enrollment.Student.FullName, enrollment.CourseId,
      enrollment.Course.Code, enrollment.EnrolledOn);
}
