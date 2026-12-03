using StudentHub.Auth;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Students.GetById;

public static class Endpoint
{
  public static RouteGroupBuilder MapGetByIdStudent(this RouteGroupBuilder group)
  {
    group.MapGet("get-by-id", async Task<Results<Ok<StudentResponse>, NotFound>> (int id, ISender sender, CancellationToken cancellationToken) =>
        await sender.Send(new GetStudentByIdQuery(id), cancellationToken) is { } student
          ? TypedResults.Ok(student)
          : TypedResults.NotFound())
      .RequireAuthorization(Policies.AdminOrTeacher)
      .WithName("GetStudentById")
      .WithSummary("Returns the student with the given id");
    return group;
  }
}
