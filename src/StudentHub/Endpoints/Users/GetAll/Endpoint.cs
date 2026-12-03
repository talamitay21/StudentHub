using StudentHub.Auth;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Users.GetAll;

public static class Endpoint
{
  public static RouteGroupBuilder MapGetAllUsers(this RouteGroupBuilder group)
  {
    group.MapGet("get-all", async Task<Ok<IReadOnlyList<UserResponse>>> (UserRole? role, ISender sender, CancellationToken cancellationToken) =>
        TypedResults.Ok(await sender.Send(new GetAllUsersQuery(role), cancellationToken)))
      .RequireAuthorization(Policies.AdminOnly)
      .WithName("GetAllUsers")
      .WithSummary("Returns all users, optionally filtered by role");
    return group;
  }
}
