using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Queries;

public sealed record GetUserByIdQuery(int Id) : IRequest<UserResponse?>;
