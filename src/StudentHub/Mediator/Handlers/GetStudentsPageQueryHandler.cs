using StudentHub.Data;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class GetStudentsPageQueryHandler(DataContext context) : IRequestHandler<GetStudentsPageQuery, PagedResult<StudentResponse>>
{
  public async Task<PagedResult<StudentResponse>> Handle(GetStudentsPageQuery request, CancellationToken cancellationToken)
  {
    int page = Math.Max(1, request.Page);
    int pageSize = Math.Clamp(request.PageSize, 1, 100);
    string? search = string.IsNullOrWhiteSpace(request.Search) ? null : request.Search.Trim();

    IQueryable<User> students = context.Users.AsNoTracking().Where(user => user.Role == UserRole.Student);
    if (search is not null)
    {
      students = students.Where(user => user.FullName.StartsWith(search));
    }

    int total = await students.CountAsync(cancellationToken);
    IReadOnlyList<StudentResponse> items = await students
      .OrderBy(user => user.FullName).ThenBy(user => user.Id)
      .Skip((page - 1) * pageSize)
      .Take(pageSize)
      .Select(StudentResponse.Projection)
      .ToListAsync(cancellationToken);

    return new PagedResult<StudentResponse>(items, total, page, pageSize);
  }
}
