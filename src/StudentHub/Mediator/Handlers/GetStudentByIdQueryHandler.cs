using StudentHub.Data;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class GetStudentByIdQueryHandler(DataContext context) : IRequestHandler<GetStudentByIdQuery, StudentResponse?>
{
  public async Task<StudentResponse?> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken) =>
    await context.Students
      .AsNoTracking()
      .Where(student => student.Id == request.Id)
      .Select(StudentResponse.Projection)
      .SingleOrDefaultAsync(cancellationToken);
}
