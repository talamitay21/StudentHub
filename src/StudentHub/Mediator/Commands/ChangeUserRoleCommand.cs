using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Commands;

public sealed record ChangeUserRoleCommand(int UserId, UserRole Role, int ActorId) : IRequest<OperationResult<UserResponse>>;
