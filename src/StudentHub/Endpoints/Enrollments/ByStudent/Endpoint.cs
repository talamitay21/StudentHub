using System.Security.Claims;
using StudentHub.Auth;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Enrollments.ByStudent;

public static class Endpoint
{
  public static RouteGroupBuilder MapGetByStudent(this RouteGroupBuilder group)
  {
    group.MapGet("by-student", async Task<Results<Ok<IReadOnlyList<EnrollmentResponse>>, ProblemHttpResult>> (int studentId, ClaimsPrincipal user, ISender sender, CancellationToken cancellationToken) =>
      {
        if (!Policies.CanActAsStudent(user, studentId))
        {
          return TypedResults.Problem(detail: "Students can only view their own enrollments.", statusCode: StatusCodes.Status403Forbidden);
        }

        return TypedResults.Ok(await sender.Send(new GetEnrollmentsByStudentQuery(studentId), cancellationToken));
      })
      .RequireAuthorization(Policies.AdminOrStudent)
      .WithName("GetEnrollmentsByStudent")
      .WithSummary("Returns the courses a student is enrolled in");
    return group;
  }
}
