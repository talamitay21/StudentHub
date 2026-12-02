using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Users.Create;

public static class Endpoint
{
  public static RouteGroupBuilder MapPostCreateUser(this RouteGroupBuilder group)
  {
    group.MapPost("create", async Task<Results<Ok<UserResponse>, ProblemHttpResult>> (CreateUserRequest request, ISender sender, CancellationToken cancellationToken) =>
        (await sender.Send(request.ToCommand(), cancellationToken)).ToHttpResult())
      .WithName("CreateUser")
      .WithSummary("Creates a user with the Admin, Teacher or Student role")
      .ProducesValidationProblem();
    return group;
  }
}
