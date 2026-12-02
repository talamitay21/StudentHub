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
