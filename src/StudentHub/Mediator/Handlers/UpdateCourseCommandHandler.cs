using StudentHub.Data;
using StudentHub.Mediator.Commands;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class UpdateCourseCommandHandler(DataContext context) : IRequestHandler<UpdateCourseCommand, OperationResult<CourseResponse>>
{
  public async Task<OperationResult<CourseResponse>> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
  {
    Course? course = await context.Courses.FindAsync([request.Id], cancellationToken);
    if (course is null)
    {
      return OperationResult<CourseResponse>.NotFound($"Course {request.Id} does not exist.");
    }

    if (await context.Courses.AnyAsync(item => item.Code == request.Code && item.Id != request.Id, cancellationToken))
    {
      return OperationResult<CourseResponse>.Conflict($"A course with code '{request.Code}' already exists.");
    }

    string? teacherError = await CourseValidation.ValidateTeacherAsync(context, request.TeacherId, cancellationToken);
    if (teacherError is not null)
    {
      return OperationResult<CourseResponse>.Invalid(teacherError);
    }

    int enrolled = await context.Enrollments.CountAsync(enrollment => enrollment.CourseId == request.Id, cancellationToken);
    if (request.Capacity < enrolled)
    {
      return OperationResult<CourseResponse>.Invalid($"Capacity cannot be lower than the {enrolled} students already enrolled.");
    }

    course.Code = request.Code;
    course.Title = request.Title;
    course.Description = request.Description;
    course.TeacherId = request.TeacherId;
    course.Capacity = request.Capacity;
    await context.SaveChangesAsync(cancellationToken);

    CourseResponse updated = await context.Courses
      .AsNoTracking()
      .Where(item => item.Id == request.Id)
      .Select(CourseResponse.Projection)
      .SingleAsync(cancellationToken);
    return OperationResult<CourseResponse>.Success(updated);
  }
}
