using StudentHub.Auth;
using StudentHub.Mediator.Commands;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Students.Delete;

public static class Endpoint
{
  public static RouteGroupBuilder MapDeleteStudent(this RouteGroupBuilder group)
  {
    group.MapDelete("delete", async Task<Results<Ok, NotFound>> (int id, ISender sender, CancellationToken cancellationToken) =>
        await sender.Send(new DeleteStudentCommand(id), cancellationToken)
          ? TypedResults.Ok()
          : TypedResults.NotFound())
      .RequireAuthorization(Policies.AdminOnly)
      .WithName("DeleteStudent")
      .WithSummary("Deletes a student");
    return group;
  }
}
