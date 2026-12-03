using System.Security.Claims;
using StudentHub.Models;

namespace StudentHub.Auth;

/// <summary>
/// Authorization policy names and the role rules behind them
/// </summary>
public static class Policies
{
  public const string AdminOnly = "AdminOnly";
  public const string AdminOrTeacher = "AdminOrTeacher";
  public const string AdminOrStudent = "AdminOrStudent";

  public static void Configure(Microsoft.AspNetCore.Authorization.AuthorizationOptions options)
  {
    options.AddPolicy(AdminOnly, policy => policy.RequireRole(nameof(UserRole.Admin)));
    options.AddPolicy(AdminOrTeacher, policy => policy.RequireRole(nameof(UserRole.Admin), nameof(UserRole.Teacher)));
    options.AddPolicy(AdminOrStudent, policy => policy.RequireRole(nameof(UserRole.Admin), nameof(UserRole.Student)));

    // Every endpoint requires a signed-in user unless it is explicitly marked AllowAnonymous
    options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
      .RequireAuthenticatedUser()
      .Build();
  }

  /// <summary>
  /// Students may only act on their own enrollments. Admins and teachers may act on any student.
  /// </summary>
  public static bool CanActAsStudent(ClaimsPrincipal principal, int studentId)
  {
    if (principal.IsInRole(nameof(UserRole.Student)))
    {
      return principal.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub) == studentId.ToString();
    }
    return true;
  }
}
