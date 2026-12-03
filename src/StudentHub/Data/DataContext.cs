using StudentHub.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Data;

public class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
{
  public DbSet<User> Users { get; set; } = null!;

  public DbSet<Course> Courses { get; set; } = null!;

  public DbSet<Enrollment> Enrollments { get; set; } = null!;

  public DbSet<PasswordResetToken> PasswordResetTokens { get; set; } = null!;

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<User>(entity =>
    {
      entity.HasIndex(user => user.Email).IsUnique();
      entity.Property(user => user.Role).HasConversion<string>().HasMaxLength(20);
      // Rows created before authentication existed get an empty hash, which can never sign in
      entity.Property(user => user.PasswordHash).HasMaxLength(256).HasDefaultValue(string.Empty);
      entity.Property(user => user.Active).HasDefaultValue(true);
    });

    modelBuilder.Entity<PasswordResetToken>(entity =>
    {
      entity.HasIndex(token => token.TokenHash).IsUnique();
      entity.HasOne(token => token.User)
        .WithMany()
        .HasForeignKey(token => token.UserId)
        .OnDelete(DeleteBehavior.Cascade);
    });

    modelBuilder.Entity<Course>(entity =>
    {
      entity.HasIndex(course => course.Code).IsUnique();
      entity.HasOne(course => course.Teacher)
        .WithMany(user => user.TeachingCourses)
        .HasForeignKey(course => course.TeacherId)
        .OnDelete(DeleteBehavior.Restrict);
    });

    modelBuilder.Entity<Enrollment>(entity =>
    {
      // A student can enroll in a course only once
      entity.HasIndex(enrollment => new { enrollment.StudentId, enrollment.CourseId }).IsUnique();
      entity.HasOne(enrollment => enrollment.Student)
        .WithMany(user => user.Enrollments)
        .HasForeignKey(enrollment => enrollment.StudentId)
        .OnDelete(DeleteBehavior.Restrict);
      entity.HasOne(enrollment => enrollment.Course)
        .WithMany(course => course.Enrollments)
        .HasForeignKey(enrollment => enrollment.CourseId)
        .OnDelete(DeleteBehavior.Cascade);
    });
  }
}
