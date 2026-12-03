using StudentHub.Auth;
using StudentHub.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Data;

public static class DataSeeder
{
  /// <summary>
  /// Adds the demo students as users with the Student role. Existing emails are left alone.
  /// </summary>
  public static async Task SeedAsync(DataContext context, CancellationToken cancellationToken = default)
  {
    foreach (User student in GetPreconfiguredStudents())
    {
      if (await context.Users.AnyAsync(user => user.Email == student.Email, cancellationToken))
      {
        continue;
      }
      context.Users.Add(student);
    }
    await context.SaveChangesAsync(cancellationToken);
  }

  // Demo dataset
  private static IEnumerable<User> GetPreconfiguredStudents() =>
  [
    new() { FullName = "Tonny Blatt", Address = "Str. 1c", Email = "tony@gmail.com", DateOfBirth = new DateTime(1991, 10, 7), Role = UserRole.Student, PasswordHash = string.Empty },
    new() { FullName = "Anitta Goldman", Address = "Str. 2c", Email = "Anita@gmail.com", DateOfBirth = new DateTime(1975, 5, 31), Role = UserRole.Student, PasswordHash = string.Empty },
    new() { FullName = "Alan Ford", Address = "Str. 3c", Email = "alan@gmail.com", DateOfBirth = new DateTime(2000, 8, 26), Role = UserRole.Student, PasswordHash = string.Empty },
    new() { FullName = "Jim Beam", Address = "Str. 4c", Email = "jim@gmail.com", DateOfBirth = new DateTime(1984, 1, 12), Role = UserRole.Student, PasswordHash = string.Empty },
    new() { FullName = "Suzanne White", Address = "Str. 5c", Email = "suzanne@gmail.com", DateOfBirth = new DateTime(1992, 3, 10), Role = UserRole.Student, PasswordHash = string.Empty },
  ];

  /// <summary>
  /// Creates one development account per role if its email is not taken yet. Passwords are for local demos only.
  /// </summary>
  public static async Task SeedDemoUsersAsync(DataContext context, CancellationToken cancellationToken = default)
  {
    foreach ((string email, string fullName, UserRole role, string password) in DemoUsers)
    {
      if (await context.Users.AnyAsync(user => user.Email == email, cancellationToken))
      {
        continue;
      }
      context.Users.Add(new User { Email = email, FullName = fullName, Role = role, PasswordHash = PasswordHashing.Hash(password) });
    }
    await context.SaveChangesAsync(cancellationToken);
  }

  public static readonly (string Email, string FullName, UserRole Role, string Password)[] DemoUsers =
  [
    ("admin@studenthub.local", "Demo Admin", UserRole.Admin, "Admin!Demo2026"),
    ("teacher@studenthub.local", "Demo Teacher", UserRole.Teacher, "Teacher!Demo2026"),
    ("student@studenthub.local", "Demo Student", UserRole.Student, "Student!Demo2026")
  ];

}
