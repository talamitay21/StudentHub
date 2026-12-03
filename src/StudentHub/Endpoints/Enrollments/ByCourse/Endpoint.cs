using StudentHub.Auth;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Enrollments.ByCourse;

public static class Endpoint
{
  public static RouteGroupBuilder MapGetByCourse(this RouteGroupBuilder group)
  {
    group.MapGet("by-course", async Task<Ok<IReadOnlyList<EnrollmentResponse>>> (int courseId, ISender sender, CancellationToken cancellationToken) =>
        TypedResults.Ok(await sender.Send(new GetEnrollmentsByCourseQuery(courseId), cancellationToken)))
      .RequireAuthorization(Policies.AdminOrTeacher)
      .WithName("GetEnrollmentsByCourse")
      .WithSummary("Returns the students enrolled in a course");
    return group;
  }
}
