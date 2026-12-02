using StudentHub.Data;
using StudentHub.Mediator.Commands;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class UnenrollStudentCommandHandler(DataContext context) : IRequestHandler<UnenrollStudentCommand, bool>
{
  public async Task<bool> Handle(UnenrollStudentCommand request, CancellationToken cancellationToken)
  {
    int removed = await context.Enrollments
      .Where(enrollment => enrollment.StudentId == request.StudentId && enrollment.CourseId == request.CourseId)
      .ExecuteDeleteAsync(cancellationToken);
    return removed > 0;
  }
}
