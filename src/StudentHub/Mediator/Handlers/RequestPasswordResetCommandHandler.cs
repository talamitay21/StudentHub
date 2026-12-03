using StudentHub.Auth;
using StudentHub.Data;
using StudentHub.Mediator.Commands;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class RequestPasswordResetCommandHandler(DataContext context, IPasswordResetSender sender)
  : IRequestHandler<RequestPasswordResetCommand, OperationResult<bool>>
{
  public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(30);

  public async Task<OperationResult<bool>> Handle(RequestPasswordResetCommand request, CancellationToken cancellationToken)
  {
    User? user = await context.Users.FirstOrDefaultAsync(candidate => candidate.Email == request.Email, cancellationToken);
    if (user is null)
    {
      return OperationResult<bool>.Success(true);
    }

    string token = ResetTokens.Create();
    context.PasswordResetTokens.Add(new PasswordResetToken
    {
      UserId = user.Id,
      TokenHash = ResetTokens.Hash(token),
      ExpiresAt = DateTime.UtcNow.Add(Lifetime)
    });
    await context.SaveChangesAsync(cancellationToken);
    await sender.SendAsync(user.Email, token, cancellationToken);
    return OperationResult<bool>.Success(true);
  }
}
