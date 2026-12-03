using System.Security.Claims;
using StudentHub.Auth;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Courses.Update;

public static class Endpoint
{
  public static RouteGroupBuilder MapPutUpdateCourse(this RouteGroupBuilder group)
  {
    group.MapPut("update", async Task<Results<Ok<CourseResponse>, ProblemHttpResult>> (UpdateCourseRequest request, ClaimsPrincipal user, ISender sender, CancellationToken cancellationToken) =>
      {
        CourseResponse? existing = await sender.Send(new GetCourseByIdQuery(request.Id), cancellationToken);
        if (existing is not null && !Policies.CanManageCourse(user, existing.TeacherId))
        {
          return TypedResults.Problem(detail: "Teachers can only change courses they teach.", statusCode: StatusCodes.Status403Forbidden);
        }

        var command = request.ToCommand();
        if (user.IsInRole(nameof(UserRole.Teacher)))
        {
          command = command with { TeacherId = Policies.CurrentUserId(user) };
        }
        return (await sender.Send(command, cancellationToken)).ToHttpResult();
      })
      .RequireAuthorization(Policies.AdminOrTeacher)
      .WithName("UpdateCourse")
      .WithSummary("Updates a course. Teachers can only update courses they teach.")
      .ProducesValidationProblem();
    return group;
  }
}
