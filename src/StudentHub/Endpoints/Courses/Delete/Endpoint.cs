using System.Security.Claims;
using StudentHub.Auth;
using StudentHub.Mediator.Commands;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Courses.Delete;

public static class Endpoint
{
  public static RouteGroupBuilder MapDeleteCourse(this RouteGroupBuilder group)
  {
    group.MapDelete("delete", async Task<Results<Ok, NotFound, ProblemHttpResult>> (int id, ClaimsPrincipal user, ISender sender, CancellationToken cancellationToken) =>
      {
        CourseResponse? existing = await sender.Send(new GetCourseByIdQuery(id), cancellationToken);
        if (existing is not null && !Policies.CanManageCourse(user, existing.TeacherId))
        {
          return TypedResults.Problem(detail: "Teachers can only delete courses they teach.", statusCode: StatusCodes.Status403Forbidden);
        }

        return await sender.Send(new DeleteCourseCommand(id), cancellationToken)
          ? TypedResults.Ok()
          : TypedResults.NotFound();
      })
      .RequireAuthorization(Policies.AdminOrTeacher)
      .WithName("DeleteCourse")
      .WithSummary("Deletes a course and its enrollments. Teachers can only delete courses they teach.");
    return group;
  }
}
