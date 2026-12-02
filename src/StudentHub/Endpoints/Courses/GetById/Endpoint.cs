using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Courses.GetById;

public static class Endpoint
{
  public static RouteGroupBuilder MapGetByIdCourse(this RouteGroupBuilder group)
  {
    group.MapGet("get-by-id", async Task<Results<Ok<CourseResponse>, NotFound>> (int id, ISender sender, CancellationToken cancellationToken) =>
        await sender.Send(new GetCourseByIdQuery(id), cancellationToken) is { } course
          ? TypedResults.Ok(course)
          : TypedResults.NotFound())
      .WithName("GetCourseById")
      .WithSummary("Returns the course with the given id");
    return group;
  }
}
