using StudentHub.Mediator.Commands;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Enrollments.Unenroll;

public static class Endpoint
{
  public static RouteGroupBuilder MapDeleteUnenroll(this RouteGroupBuilder group)
  {
    group.MapDelete("unenroll", async Task<Results<Ok, NotFound>> (int studentId, int courseId, ISender sender, CancellationToken cancellationToken) =>
        await sender.Send(new UnenrollStudentCommand(studentId, courseId), cancellationToken)
          ? TypedResults.Ok()
          : TypedResults.NotFound())
      .WithName("UnenrollStudent")
      .WithSummary("Removes a student from a course");
    return group;
  }
}
