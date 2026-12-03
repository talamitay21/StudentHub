using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Commands;

public sealed record CreateUserCommand(string Email, string FullName, UserRole Role, string Password)
  : IRequest<OperationResult<UserResponse>>;
