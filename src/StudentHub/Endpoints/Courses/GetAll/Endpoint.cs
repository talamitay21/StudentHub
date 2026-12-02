using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Courses.GetAll;

public static class Endpoint
{
  public static RouteGroupBuilder MapGetAllCourses(this RouteGroupBuilder group)
  {
    group.MapGet("get-all", async Task<Ok<IReadOnlyList<CourseResponse>>> (ISender sender, CancellationToken cancellationToken) =>
        TypedResults.Ok(await sender.Send(new GetAllCoursesQuery(), cancellationToken)))
      .WithName("GetAllCourses")
      .WithSummary("Returns all courses");
    return group;
  }
}
