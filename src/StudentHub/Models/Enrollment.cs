namespace StudentHub.Models;

/// <summary>
/// Join entity between a student (a <see cref="User"/> with the Student role) and a <see cref="Course"/>.
/// </summary>
public class Enrollment
{
  public int Id { get; set; }

  public int StudentId { get; set; }

  public User Student { get; set; } = null!;

  public int CourseId { get; set; }

  public Course Course { get; set; } = null!;

  public DateTime EnrolledOn { get; set; }
}
