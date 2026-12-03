using StudentHub.Auth;
using StudentHub.Mediator.Commands;
using MediatR;
using StudentHub.Mediator;
using StudentHub.Endpoints;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Students.Delete;

public static class Endpoint
{
  public static RouteGroupBuilder MapDeleteStudent(this RouteGroupBuilder group)
  {
    group.MapDelete("delete", async Task<Results<Ok, ProblemHttpResult>> (int id, ISender sender, CancellationToken cancellationToken) =>
      {
        OperationResult<bool> result = await sender.Send(new DeleteStudentCommand(id), cancellationToken);
        return result.Status == OperationStatus.Success ? TypedResults.Ok() : result.ToProblem();
      })
      .RequireAuthorization(Policies.AdminOnly)
      .WithName("DeleteStudent")
      .WithSummary("Deletes a student");
    return group;
  }
}
