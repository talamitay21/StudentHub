using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using StudentHub.Endpoints;

namespace StudentHub.Endpoints.Auth.ResetPassword;

public static class Endpoint
{
  public static RouteGroupBuilder MapPostResetPassword(this RouteGroupBuilder group)
  {
    group.MapPost("reset-password", async Task<Results<NoContent, ProblemHttpResult>> (ResetPasswordRequest request, ISender sender, CancellationToken cancellationToken) =>
      {
        var result = await sender.Send(request.ToCommand(), cancellationToken);
        if (result.Status == Mediator.OperationStatus.Success)
        {
          return TypedResults.NoContent();
        }
        return result.ToProblem();
      })
      .WithName("ResetPassword")
      .WithSummary("Sets a new password using a reset link token. The token can be used once.")
      .AllowAnonymous()
      .ProducesValidationProblem();
    return group;
  }
}
