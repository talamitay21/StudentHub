using StudentHub.Data;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class GetAllUsersQueryHandler(DataContext context) : IRequestHandler<GetAllUsersQuery, IReadOnlyList<UserResponse>>
{
  public async Task<IReadOnlyList<UserResponse>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken) =>
    await context.Users
      .AsNoTracking()
      .Where(user => request.Role == null || user.Role == request.Role)
      .OrderBy(user => user.FullName)
      .Select(UserResponse.Projection)
      .ToListAsync(cancellationToken);
}
