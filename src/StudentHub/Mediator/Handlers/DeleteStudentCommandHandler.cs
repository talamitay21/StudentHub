using StudentHub.Data;
using StudentHub.Mediator.Commands;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class DeleteStudentCommandHandler(DataContext context) : IRequestHandler<DeleteStudentCommand, bool>
{
  public async Task<bool> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
  {
    // Single DELETE statement, no need to load the entity first
    int deleted = await context.Students
      .Where(student => student.Id == request.Id)
      .ExecuteDeleteAsync(cancellationToken);
    return deleted > 0;
  }
}
