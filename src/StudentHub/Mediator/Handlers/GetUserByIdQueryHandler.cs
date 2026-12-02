using StudentHub.Data;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class GetUserByIdQueryHandler(DataContext context) : IRequestHandler<GetUserByIdQuery, UserResponse?>
{
  public async Task<UserResponse?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken) =>
    await context.Users
      .AsNoTracking()
      .Where(user => user.Id == request.Id)
      .Select(UserResponse.Projection)
      .FirstOrDefaultAsync(cancellationToken);
}
