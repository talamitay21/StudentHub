using StudentHub.Auth;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Users.Page;

public static class Endpoint
{
  public static RouteGroupBuilder MapGetUsersPage(this RouteGroupBuilder group)
  {
    group.MapGet("page", async Task<Ok<PagedResult<UserResponse>>> (UserRole? role, string? search, int page, int pageSize, ISender sender, CancellationToken cancellationToken) =>
        TypedResults.Ok(await sender.Send(new GetUsersPageQuery(role, search, page < 1 ? 1 : page, pageSize < 1 ? 20 : pageSize), cancellationToken)))
      .RequireAuthorization(Policies.AdminOnly)
      .WithName("GetUsersPage")
      .WithSummary("Returns one page of users (name-prefix search and optional role filter), using the usp_SearchUsers stored procedure");
    return group;
  }
}
