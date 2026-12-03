using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Auth.Login;

public static class Endpoint
{
  public static RouteGroupBuilder MapPostLogin(this RouteGroupBuilder group)
  {
    group.MapPost("login", async Task<Results<Ok<AuthTokenResponse>, ProblemHttpResult>> (LoginRequest request, ISender sender, CancellationToken cancellationToken) =>
        (await sender.Send(request.ToCommand(), cancellationToken)).ToHttpResult())
      .WithName("Login")
      .WithSummary("Signs in with email and password and returns a bearer token")
      .AllowAnonymous()
      .ProducesValidationProblem();
    return group;
  }
}
