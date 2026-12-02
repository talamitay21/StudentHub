using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Queries;

public sealed record GetAllUsersQuery(UserRole? Role) : IRequest<IReadOnlyList<UserResponse>>;
