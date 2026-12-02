using StudentHub.Mediator.Commands;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Courses.Delete;

public static class Endpoint
{
  public static RouteGroupBuilder MapDeleteCourse(this RouteGroupBuilder group)
  {
    group.MapDelete("delete", async Task<Results<Ok, NotFound>> (int id, ISender sender, CancellationToken cancellationToken) =>
        await sender.Send(new DeleteCourseCommand(id), cancellationToken)
          ? TypedResults.Ok()
          : TypedResults.NotFound())
      .WithName("DeleteCourse")
      .WithSummary("Deletes a course and its enrollments");
    return group;
  }
}
