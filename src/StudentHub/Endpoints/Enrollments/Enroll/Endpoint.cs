using System.Security.Claims;
using StudentHub.Auth;
using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Enrollments.Enroll;

public static class Endpoint
{
  public static RouteGroupBuilder MapPostEnroll(this RouteGroupBuilder group)
  {
    group.MapPost("enroll", async Task<Results<Ok<EnrollmentResponse>, ProblemHttpResult>> (EnrollRequest request, ClaimsPrincipal user, ISender sender, CancellationToken cancellationToken) =>
        !Policies.CanActAsStudent(user, request.StudentId)
          ? TypedResults.Problem(detail: "Students can only enroll themselves.", statusCode: StatusCodes.Status403Forbidden)
          : (await sender.Send(request.ToCommand(), cancellationToken)).ToHttpResult())
      .RequireAuthorization(Policies.AdminOrStudent)
      .WithName("EnrollStudent")
      .WithSummary("Enrolls a student in a course (fails when the course is full or the student is already enrolled)")
      .ProducesValidationProblem();
    return group;
  }
}
