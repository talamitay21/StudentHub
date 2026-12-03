using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Auth.ForgotPassword;

public static class Endpoint
{
  public static RouteGroupBuilder MapPostForgotPassword(this RouteGroupBuilder group)
  {
    // Always answers 200, whether or not the email belongs to an account, so the endpoint cannot be used to find accounts
    group.MapPost("forgot-password", async Task<Ok> (ForgotPasswordRequest request, ISender sender, CancellationToken cancellationToken) =>
      {
        await sender.Send(request.ToCommand(), cancellationToken);
        return TypedResults.Ok();
      })
      .WithName("ForgotPassword")
      .WithSummary("Sends a password reset link if the email belongs to an account")
      .AllowAnonymous()
      .ProducesValidationProblem();
    return group;
  }
}
