using System.Security.Claims;
using StudentHub.Auth;
using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Courses.Create;

public static class Endpoint
{
  public static RouteGroupBuilder MapPostCreateCourse(this RouteGroupBuilder group)
  {
    group.MapPost("create", async Task<Results<Ok<CourseResponse>, ProblemHttpResult>> (CreateCourseRequest request, ClaimsPrincipal user, ISender sender, CancellationToken cancellationToken) =>
      {
        var command = request.ToCommand();
        // A teacher who creates a course becomes its teacher
        if (user.IsInRole(nameof(UserRole.Teacher)))
        {
          command = command with { TeacherId = Policies.CurrentUserId(user) };
        }
        return (await sender.Send(command, cancellationToken)).ToHttpResult();
      })
      .RequireAuthorization(Policies.AdminOrTeacher)
      .WithName("CreateCourse")
      .WithSummary("Creates a course. Teachers are assigned as the course teacher.")
      .ProducesValidationProblem();
    return group;
  }
}
