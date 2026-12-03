using System.Security.Claims;
using StudentHub.Auth;
using StudentHub.Mediator.Commands;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints.Enrollments.Unenroll;

public static class Endpoint
{
  public static RouteGroupBuilder MapDeleteUnenroll(this RouteGroupBuilder group)
  {
    group.MapDelete("unenroll", async Task<Results<Ok, NotFound, ProblemHttpResult>> (int studentId, int courseId, ClaimsPrincipal user, ISender sender, CancellationToken cancellationToken) =>
        !Policies.CanActAsStudent(user, studentId)
          ? TypedResults.Problem(detail: "Students can only remove their own enrollments.", statusCode: StatusCodes.Status403Forbidden)
          : await sender.Send(new UnenrollStudentCommand(studentId, courseId), cancellationToken)
            ? TypedResults.Ok()
            : TypedResults.NotFound())
      .RequireAuthorization(Policies.AdminOrStudent)
      .WithName("UnenrollStudent")
      .WithSummary("Removes a student from a course");
    return group;
  }
}
