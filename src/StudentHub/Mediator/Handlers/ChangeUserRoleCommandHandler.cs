using StudentHub.Data;
using StudentHub.Mediator.Commands;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class ChangeUserRoleCommandHandler(DataContext context) : IRequestHandler<ChangeUserRoleCommand, OperationResult<UserResponse>>
{
  public async Task<OperationResult<UserResponse>> Handle(ChangeUserRoleCommand request, CancellationToken cancellationToken)
  {
    // Admins cannot change their own role, so an admin cannot lock the system out
    if (request.UserId == request.ActorId)
    {
      return OperationResult<UserResponse>.Invalid("You cannot change your own role.");
    }

    User? user = await context.Users.FirstOrDefaultAsync(candidate => candidate.Id == request.UserId, cancellationToken);
    if (user is null)
    {
      return OperationResult<UserResponse>.NotFound($"User {request.UserId} was not found.");
    }

    user.Role = request.Role;
    await context.SaveChangesAsync(cancellationToken);
    return OperationResult<UserResponse>.Success(UserResponse.From(user));
  }
}
