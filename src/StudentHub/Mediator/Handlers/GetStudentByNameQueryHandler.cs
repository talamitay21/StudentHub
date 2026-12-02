using StudentHub.Data;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class GetStudentByNameQueryHandler(DataContext context) : IRequestHandler<GetStudentByNameQuery, IReadOnlyList<StudentResponse>>
{
  public async Task<IReadOnlyList<StudentResponse>> Handle(GetStudentByNameQuery request, CancellationToken cancellationToken) =>
    await context.Students
      .AsNoTracking()
      .Where(student => student.Name == request.Name)
      .OrderBy(student => student.Id)
      .Select(StudentResponse.Projection)
      .ToListAsync(cancellationToken);
}
