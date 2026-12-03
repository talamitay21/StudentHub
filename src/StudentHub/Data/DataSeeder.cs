using StudentHub.Auth;
using StudentHub.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Data;

public static class DataSeeder
{
  public static async Task SeedAsync(DataContext context, CancellationToken cancellationToken = default)
  {
    if (await context.Students.AnyAsync(cancellationToken))
    {
      return;
    }

    context.Students.AddRange(GetPreconfiguredStudents());
    await context.SaveChangesAsync(cancellationToken);
  }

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

  // Demo dataset
  private static IEnumerable<Student> GetPreconfiguredStudents() =>
  [
    new() { Name = "Tonny Blatt", Address = "Str. 1c", Email = "tony@gmail.com", DateOfBirth = new DateTime(1991, 10, 7) },
    new() { Name = "Anitta Goldman", Address = "Str. 2c", Email = "Anita@gmail.com", DateOfBirth = new DateTime(1975, 5, 31) },
    new() { Name = "Alan Ford", Address = "Str. 3c", Email = "alan@gmail.com", DateOfBirth = new DateTime(2000, 8, 26) },
    new() { Name = "Jim Beam", Address = "Str. 4c", Email = "jim@gmail.com", DateOfBirth = new DateTime(1984, 1, 12) },
    new() { Name = "Suzanne White", Address = "Str. 5c", Email = "suzanne@gmail.com", DateOfBirth = new DateTime(1992, 3, 10) },
  ];
}
