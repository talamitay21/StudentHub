using StudentHub.Data;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class GetStudentByNameQueryHandler(DataContext context) : IRequestHandler<GetStudentByNameQuery, IReadOnlyList<StudentResponse>>
{
  public async Task<IReadOnlyList<StudentResponse>> Handle(GetStudentByNameQuery request, CancellationToken cancellationToken) =>
    await context.Users
      .AsNoTracking()
      .Where(user => user.Role == UserRole.Student && user.FullName == request.Name)
      .OrderBy(user => user.Id)
      .Select(StudentResponse.Projection)
      .ToListAsync(cancellationToken);
}
