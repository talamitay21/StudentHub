using System.ComponentModel.DataAnnotations;

namespace StudentHub.Models;

/// <summary>
/// A person who can sign in. Students enroll in courses, teachers are assigned to courses.
/// </summary>
public class User
{
  [Key]
  public int Id { get; set; }

  [Required]
  [EmailAddress]
  [StringLength(256)]
  public string Email { get; set; } = string.Empty;

  [Required]
  [StringLength(100)]
  public string FullName { get; set; } = string.Empty;

  /// <summary>PBKDF2 hash of the password. Never returned by the API.</summary>
  [Required]
  [StringLength(256)]
  public string PasswordHash { get; set; } = string.Empty;

  public UserRole Role { get; set; }

  /// <summary>Student details; only used when Role is Student</summary>
  [StringLength(200)]
  public string? Address { get; set; }

  public DateTime? DateOfBirth { get; set; }

  public bool Active { get; set; } = true;

  public ICollection<Course> TeachingCourses { get; set; } = [];

  public ICollection<Enrollment> Enrollments { get; set; } = [];
}
