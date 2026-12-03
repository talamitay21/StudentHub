using System.Linq.Expressions;

namespace StudentHub.Models;

/// <summary>
/// Student as returned by the API. Students are users with the Student role.
/// </summary>
public sealed record StudentResponse(int Id, string Name, string? Address, string Email, DateTime? DateOfBirth, bool? Active)
{
  /// <summary>
  /// Projection used by the queries, so EF Core selects only these columns and tracks nothing
  /// </summary>
  public static Expression<Func<User, StudentResponse>> Projection { get; } =
    user => new StudentResponse(user.Id, user.FullName, user.Address, user.Email, user.DateOfBirth, user.Active);

  public static StudentResponse From(User user) =>
    new(user.Id, user.FullName, user.Address, user.Email, user.DateOfBirth, user.Active);
}
