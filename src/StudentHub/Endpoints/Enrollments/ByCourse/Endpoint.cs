using System.Security.Claims;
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
    group.MapGet("by-course", async Task<Results<Ok<IReadOnlyList<EnrollmentResponse>>, ProblemHttpResult>> (int courseId, ClaimsPrincipal user, ISender sender, CancellationToken cancellationToken) =>
      {
        CourseResponse? course = await sender.Send(new GetCourseByIdQuery(courseId), cancellationToken);
        if (course is not null && !Policies.CanManageCourse(user, course.TeacherId))
        {
          return TypedResults.Problem(detail: "Teachers can only view rosters of courses they teach.", statusCode: StatusCodes.Status403Forbidden);
        }

        return TypedResults.Ok(await sender.Send(new GetEnrollmentsByCourseQuery(courseId), cancellationToken));
      })
      .RequireAuthorization(Policies.AdminOrTeacher)
      .WithName("GetEnrollmentsByCourse")
      .WithSummary("Returns the students enrolled in a course. Teachers can only view their own courses.");
    return group;
  }
}
