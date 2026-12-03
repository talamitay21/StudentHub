using StudentHub.Auth;
using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Courses.Create;

public static class Endpoint
{
  public static RouteGroupBuilder MapPostCreateCourse(this RouteGroupBuilder group)
  {
    group.MapPost("create", async Task<Results<Ok<CourseResponse>, ProblemHttpResult>> (CreateCourseRequest request, ISender sender, CancellationToken cancellationToken) =>
        (await sender.Send(request.ToCommand(), cancellationToken)).ToHttpResult())
      .RequireAuthorization(Policies.AdminOrTeacher)
      .WithName("CreateCourse")
      .WithSummary("Creates a course")
      .ProducesValidationProblem();
    return group;
  }
}
