using StudentHub.Auth;
using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Students.Update;

public static class Endpoint
{
  public static RouteGroupBuilder MapPutUpdateStudent(this RouteGroupBuilder group)
  {
    group.MapPut("update", async Task<Results<Ok<StudentResponse>, NotFound>> (UpdateStudentRequest request, ISender sender, CancellationToken cancellationToken) =>
        await sender.Send(request.ToCommand(), cancellationToken) is { } student
          ? TypedResults.Ok(student)
          : TypedResults.NotFound())
      .RequireAuthorization(Policies.AdminOnly)
      .WithName("UpdateStudent")
      .WithSummary("Updates a student")
      .ProducesValidationProblem();
    return group;
  }
}
