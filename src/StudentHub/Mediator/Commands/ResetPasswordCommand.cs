using MediatR;

namespace StudentHub.Mediator.Commands;

public sealed record ResetPasswordCommand(string Token, string NewPassword) : IRequest<OperationResult<bool>>;
