using StudentHub.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Enrollments.Enroll;

public static class Endpoint
{
  public static RouteGroupBuilder MapPostEnroll(this RouteGroupBuilder group)
  {
    group.MapPost("enroll", async Task<Results<Ok<EnrollmentResponse>, ProblemHttpResult>> (EnrollRequest request, ISender sender, CancellationToken cancellationToken) =>
        (await sender.Send(request.ToCommand(), cancellationToken)).ToHttpResult())
      .WithName("EnrollStudent")
      .WithSummary("Enrolls a student in a course (fails when the course is full or the student is already enrolled)")
      .ProducesValidationProblem();
    return group;
  }
}
