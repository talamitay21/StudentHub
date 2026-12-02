using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Courses.Update;

public static class Endpoint
{
  public static RouteGroupBuilder MapPutUpdateCourse(this RouteGroupBuilder group)
  {
    group.MapPut("update", async Task<Results<Ok<CourseResponse>, ProblemHttpResult>> (UpdateCourseRequest request, ISender sender, CancellationToken cancellationToken) =>
        (await sender.Send(request.ToCommand(), cancellationToken)).ToHttpResult())
      .WithName("UpdateCourse")
      .WithSummary("Updates a course")
      .ProducesValidationProblem();
    return group;
  }
}
