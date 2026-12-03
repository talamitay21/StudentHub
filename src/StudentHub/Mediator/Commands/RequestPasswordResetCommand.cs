using MediatR;

namespace StudentHub.Mediator.Commands;

/// <summary>Always succeeds, so the response never reveals whether the email belongs to an account</summary>
public sealed record RequestPasswordResetCommand(string Email) : IRequest<OperationResult<bool>>;
