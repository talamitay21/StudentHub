using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using StudentHub.Auth;
using StudentHub.Mediator.Commands;
using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Users.ChangeRole;

public sealed record ChangeRoleRequest
{
  [Range(1, int.MaxValue)]
  public int Id { get; init; }

  public UserRole Role { get; init; }
}

public static class Endpoint
{
  public static RouteGroupBuilder MapPutChangeRole(this RouteGroupBuilder group)
  {
    group.MapPut("change-role", async Task<Results<Ok<UserResponse>, ProblemHttpResult>> (ChangeRoleRequest request, ClaimsPrincipal user, ISender sender, CancellationToken cancellationToken) =>
        (await sender.Send(new ChangeUserRoleCommand(request.Id, request.Role, Policies.CurrentUserId(user) ?? 0), cancellationToken)).ToHttpResult())
      .RequireAuthorization(Policies.AdminOnly)
      .WithName("ChangeUserRole")
      .WithSummary("Changes a user's role. Admins cannot change their own role.")
      .ProducesValidationProblem();
    return group;
  }
}
