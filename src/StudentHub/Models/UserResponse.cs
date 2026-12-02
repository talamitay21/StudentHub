using System.Linq.Expressions;

namespace StudentHub.Models;

/// <summary>
/// User as returned by the API (read model)
/// </summary>
public sealed record UserResponse(int Id, string Email, string FullName, UserRole Role)
{
  public static Expression<Func<User, UserResponse>> Projection { get; } =
    user => new UserResponse(user.Id, user.Email, user.FullName, user.Role);

  public static UserResponse From(User user) => new(user.Id, user.Email, user.FullName, user.Role);
}
