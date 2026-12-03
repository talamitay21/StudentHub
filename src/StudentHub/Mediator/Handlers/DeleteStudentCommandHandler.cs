using StudentHub.Data;
using StudentHub.Mediator.Commands;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class DeleteStudentCommandHandler(DataContext context) : IRequestHandler<DeleteStudentCommand, OperationResult<bool>>
{
  public async Task<OperationResult<bool>> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
  {
    bool exists = await context.Users.AnyAsync(
      user => user.Id == request.Id && user.Role == UserRole.Student, cancellationToken);
    if (!exists)
    {
      return OperationResult<bool>.NotFound($"Student {request.Id} was not found.");
    }

    // Enrollments are kept intact: a student with enrollments must be removed from those courses first
    bool enrolled = await context.Enrollments.AnyAsync(enrollment => enrollment.StudentId == request.Id, cancellationToken);
    if (enrolled)
    {
      return OperationResult<bool>.Conflict("The student is enrolled in one or more courses. Remove the enrollments first.");
    }

    await context.Users
      .Where(user => user.Id == request.Id && user.Role == UserRole.Student)
      .ExecuteDeleteAsync(cancellationToken);
    return OperationResult<bool>.Success(true);
  }
}
