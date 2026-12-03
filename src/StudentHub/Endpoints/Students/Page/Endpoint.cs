using StudentHub.Auth;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Students.Page;

public static class Endpoint
{
  public static RouteGroupBuilder MapGetStudentsPage(this RouteGroupBuilder group)
  {
    group.MapGet("page", async Task<Ok<PagedResult<StudentResponse>>> (string? search, int page, int pageSize, ISender sender, CancellationToken cancellationToken) =>
        TypedResults.Ok(await sender.Send(new GetStudentsPageQuery(search, page < 1 ? 1 : page, pageSize < 1 ? 20 : pageSize), cancellationToken)))
      .RequireAuthorization(Policies.AdminOrTeacher)
      .WithName("GetStudentsPage")
      .WithSummary("Returns one page of students (name-prefix search)");
    return group;
  }
}
