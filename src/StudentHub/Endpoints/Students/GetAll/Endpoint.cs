using StudentHub.Auth;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Students.GetAll;

public static class Endpoint
{
  public static RouteGroupBuilder MapGetAllStudents(this RouteGroupBuilder group)
  {
    group.MapGet("get-all", async Task<Ok<IReadOnlyList<StudentResponse>>> (ISender sender, CancellationToken cancellationToken) =>
        TypedResults.Ok(await sender.Send(new GetAllStudentsQuery(), cancellationToken)))
      .RequireAuthorization(Policies.AdminOrTeacher)
      .WithName("GetAllStudents")
      .WithSummary("Returns all students, ordered by name");
    return group;
  }
}
