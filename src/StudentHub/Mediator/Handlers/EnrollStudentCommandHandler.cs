using StudentHub.Data;
using StudentHub.Mediator.Commands;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class EnrollStudentCommandHandler(DataContext context) : IRequestHandler<EnrollStudentCommand, OperationResult<EnrollmentResponse>>
{
  public async Task<OperationResult<EnrollmentResponse>> Handle(EnrollStudentCommand request, CancellationToken cancellationToken)
  {
    bool isStudent = await context.Users.AnyAsync(user => user.Id == request.StudentId && user.Role == UserRole.Student, cancellationToken);
    if (!isStudent)
    {
      return OperationResult<EnrollmentResponse>.NotFound($"Student {request.StudentId} does not exist.");
    }

    Course? course = await context.Courses.FindAsync([request.CourseId], cancellationToken);
    if (course is null)
    {
      return OperationResult<EnrollmentResponse>.NotFound($"Course {request.CourseId} does not exist.");
    }

    if (await context.Enrollments.AnyAsync(enrollment => enrollment.StudentId == request.StudentId && enrollment.CourseId == request.CourseId, cancellationToken))
    {
      return OperationResult<EnrollmentResponse>.Conflict("The student is already enrolled in this course.");
    }

    int enrolled = await context.Enrollments.CountAsync(enrollment => enrollment.CourseId == request.CourseId, cancellationToken);
    if (enrolled >= course.Capacity)
    {
      return OperationResult<EnrollmentResponse>.Conflict($"Course {course.Code} is full ({course.Capacity} students).");
    }

    Enrollment enrollment = new() { StudentId = request.StudentId, CourseId = request.CourseId, EnrolledOn = DateTime.UtcNow };
    context.Enrollments.Add(enrollment);
    await context.SaveChangesAsync(cancellationToken);

    EnrollmentResponse created = await context.Enrollments
      .AsNoTracking()
      .Where(item => item.Id == enrollment.Id)
      .Select(EnrollmentResponse.Projection)
      .SingleAsync(cancellationToken);
    return OperationResult<EnrollmentResponse>.Success(created);
  }
}
