using StudentHub.Data;
using StudentHub.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

/// <summary>
/// Checks shared by the course create and update handlers
/// </summary>
internal static class CourseValidation
{
  /// <summary>
  /// Returns an error message when the teacher does not exist or is not a teacher, otherwise null
  /// </summary>
  public static async Task<string?> ValidateTeacherAsync(DataContext context, int? teacherId, CancellationToken cancellationToken)
  {
    if (teacherId is null)
    {
      return null;
    }

    UserRole? role = await context.Users
      .Where(user => user.Id == teacherId)
      .Select(user => (UserRole?)user.Role)
      .FirstOrDefaultAsync(cancellationToken);

    return role switch
    {
      null => $"Teacher {teacherId} does not exist.",
      UserRole.Teacher => null,
      _ => $"User {teacherId} is not a teacher."
    };
  }
}
