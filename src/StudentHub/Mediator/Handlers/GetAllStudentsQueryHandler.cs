using StudentHub.Data;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class GetAllStudentsQueryHandler(DataContext context) : IRequestHandler<GetAllStudentsQuery, IReadOnlyList<StudentResponse>>
{
  public async Task<IReadOnlyList<StudentResponse>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken) =>
    await context.Students
      .AsNoTracking()
      .OrderBy(student => student.Name)
      .Select(StudentResponse.Projection)
      .ToListAsync(cancellationToken);
}
