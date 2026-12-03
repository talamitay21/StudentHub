using StudentHub.Auth;
using StudentHub.Data;
using StudentHub.Mediator.Commands;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class ResetPasswordCommandHandler(DataContext context) : IRequestHandler<ResetPasswordCommand, OperationResult<bool>>
{
  public async Task<OperationResult<bool>> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
  {
    string hash = ResetTokens.Hash(request.Token);
    DateTime now = DateTime.UtcNow;

    var token = await context.PasswordResetTokens
      .AsNoTracking()
      .Where(candidate => candidate.TokenHash == hash && candidate.UsedAt == null && candidate.ExpiresAt > now)
      .Select(candidate => new { candidate.Id, candidate.UserId })
      .FirstOrDefaultAsync(cancellationToken);
    if (token is null)
    {
      return OperationResult<bool>.Invalid("The reset link is invalid or has expired.");
    }

    // Claim the token in one conditional update, so two requests with the same link cannot both succeed
    int claimed = await context.PasswordResetTokens
      .Where(candidate => candidate.Id == token.Id && candidate.UsedAt == null)
      .ExecuteUpdateAsync(setters => setters.SetProperty(candidate => candidate.UsedAt, now), cancellationToken);
    if (claimed == 0)
    {
      return OperationResult<bool>.Invalid("The reset link is invalid or has expired.");
    }

    // Retire any other outstanding links for this user
    await context.PasswordResetTokens
      .Where(candidate => candidate.UserId == token.UserId && candidate.UsedAt == null)
      .ExecuteUpdateAsync(setters => setters.SetProperty(candidate => candidate.UsedAt, now), cancellationToken);

    await context.Users
      .Where(user => user.Id == token.UserId)
      .ExecuteUpdateAsync(setters => setters.SetProperty(user => user.PasswordHash, PasswordHashing.Hash(request.NewPassword)), cancellationToken);
    return OperationResult<bool>.Success(true);
  }
}
