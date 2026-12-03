using StudentHub.Endpoints.Enrollments.ByCourse;
using StudentHub.Endpoints.Enrollments.ByStudent;
using StudentHub.Endpoints.Enrollments.Enroll;
using StudentHub.Endpoints.Enrollments.Unenroll;

namespace StudentHub.Endpoints.Enrollments;

public static class EnrollmentEndpoints
{
  public static IEndpointRouteBuilder MapEnrollmentEndpoints(this IEndpointRouteBuilder app)
  {
    app.MapGroup("enrollment")
      .WithTags("Enrollments")
      .MapPostEnroll()
      .MapDeleteUnenroll()
      .MapGetByCourse()
      .MapGetByStudent();
    return app;
  }
}
