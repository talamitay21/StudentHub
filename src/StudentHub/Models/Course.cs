using System.ComponentModel.DataAnnotations;

namespace StudentHub.Models;

/// <summary>
/// A course with a unique code, an optional teacher and a maximum number of enrolled students.
/// </summary>
public class Course
{
  [Key]
  public int Id { get; set; }

  [Required]
  [StringLength(20)]
  public string Code { get; set; } = string.Empty;

  [Required]
  [StringLength(200)]
  public string Title { get; set; } = string.Empty;

  [StringLength(2000)]
  public string? Description { get; set; }

  public int? TeacherId { get; set; }

  public User? Teacher { get; set; }

  public int Capacity { get; set; }

  public ICollection<Enrollment> Enrollments { get; set; } = [];
}
