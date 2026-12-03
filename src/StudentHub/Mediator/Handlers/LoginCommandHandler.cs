using StudentHub.Auth;
using StudentHub.Data;
using StudentHub.Mediator.Commands;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class LoginCommandHandler(DataContext context, TokenService tokens) : IRequestHandler<LoginCommand, OperationResult<AuthTokenResponse>>
{
  // Same message for unknown email and wrong password, so the API does not reveal which accounts exist
  private const string InvalidCredentials = "Invalid email or password.";

  public async Task<OperationResult<AuthTokenResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
  {
    User? user = await context.Users.FirstOrDefaultAsync(candidate => candidate.Email == request.Email, cancellationToken);
    if (user is null || string.IsNullOrEmpty(user.PasswordHash) || !PasswordHashing.Verify(request.Password, user.PasswordHash))
    {
      return OperationResult<AuthTokenResponse>.Unauthorized(InvalidCredentials);
    }

    (string token, int expiresIn) = tokens.CreateToken(user);
    return OperationResult<AuthTokenResponse>.Success(new AuthTokenResponse(token, "Bearer", expiresIn, UserResponse.From(user)));
  }
}
