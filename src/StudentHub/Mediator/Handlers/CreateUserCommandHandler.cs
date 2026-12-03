using StudentHub.Auth;
using StudentHub.Data;
using StudentHub.Mediator.Commands;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class CreateUserCommandHandler(DataContext context) : IRequestHandler<CreateUserCommand, OperationResult<UserResponse>>
{
  public async Task<OperationResult<UserResponse>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
  {
    bool emailTaken = await context.Users.AnyAsync(user => user.Email == request.Email, cancellationToken);
    if (emailTaken)
    {
      return OperationResult<UserResponse>.Conflict($"A user with email '{request.Email}' already exists.");
    }

    User user = new()
    {
      Email = request.Email,
      FullName = request.FullName,
      Role = request.Role,
      PasswordHash = PasswordHashing.Hash(request.Password)
    };
    context.Users.Add(user);
    await context.SaveChangesAsync(cancellationToken);
    return OperationResult<UserResponse>.Success(UserResponse.From(user));
  }
}
