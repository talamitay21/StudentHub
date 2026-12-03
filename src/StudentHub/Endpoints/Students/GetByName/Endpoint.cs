using StudentHub.Auth;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Students.GetByName;

public static class Endpoint
{
  public static RouteGroupBuilder MapGetByNameStudent(this RouteGroupBuilder group)
  {
    group.MapGet("get-by-name", async Task<Results<Ok<IReadOnlyList<StudentResponse>>, NotFound>> (string name, ISender sender, CancellationToken cancellationToken) =>
        await sender.Send(new GetStudentByNameQuery(name), cancellationToken) is { Count: > 0 } students
          ? TypedResults.Ok(students)
          : TypedResults.NotFound())
      .RequireAuthorization(Policies.AdminOrTeacher)
      .WithName("GetStudentsByName")
      .WithSummary("Returns all students with the given name (names are not unique)");
    return group;
  }
}
