using StudentHub.Auth;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Users.GetById;

public static class Endpoint
{
  public static RouteGroupBuilder MapGetByIdUser(this RouteGroupBuilder group)
  {
    group.MapGet("get-by-id", async Task<Results<Ok<UserResponse>, NotFound>> (int id, ISender sender, CancellationToken cancellationToken) =>
        await sender.Send(new GetUserByIdQuery(id), cancellationToken) is { } user
          ? TypedResults.Ok(user)
          : TypedResults.NotFound())
      .RequireAuthorization(Policies.AdminOnly)
      .WithName("GetUserById")
      .WithSummary("Returns the user with the given id");
    return group;
  }
}
