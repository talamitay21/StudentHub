using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Commands;

public sealed record LoginCommand(string Email, string Password) : IRequest<OperationResult<AuthTokenResponse>>;
