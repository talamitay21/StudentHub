using StudentHub.Auth;
using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using StudentHub.Endpoints;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Students.Create;

public static class Endpoint
{
  public static RouteGroupBuilder MapPostCreateStudent(this RouteGroupBuilder group)
  {
    // The request is validated before the handler runs (AddValidation in Program.cs)
    group.MapPost("create", async Task<Results<Ok<StudentResponse>, ProblemHttpResult>> (CreateStudentRequest request, ISender sender, CancellationToken cancellationToken) =>
        (await sender.Send(request.ToCommand(), cancellationToken)).ToHttpResult())
      .RequireAuthorization(Policies.AdminOnly)
      .WithName("CreateStudent")
      .WithSummary("Creates a student")
      .ProducesValidationProblem();
    return group;
  }
}
