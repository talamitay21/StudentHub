using StudentHub.Data;
using StudentHub.Mediator.Commands;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class CreateCourseCommandHandler(DataContext context) : IRequestHandler<CreateCourseCommand, OperationResult<CourseResponse>>
{
  public async Task<OperationResult<CourseResponse>> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
  {
    if (await context.Courses.AnyAsync(course => course.Code == request.Code, cancellationToken))
    {
      return OperationResult<CourseResponse>.Conflict($"A course with code '{request.Code}' already exists.");
    }

    string? teacherError = await CourseValidation.ValidateTeacherAsync(context, request.TeacherId, cancellationToken);
    if (teacherError is not null)
    {
      return OperationResult<CourseResponse>.Invalid(teacherError);
    }

    Course course = new()
    {
      Code = request.Code,
      Title = request.Title,
      Description = request.Description,
      TeacherId = request.TeacherId,
      Capacity = request.Capacity
    };
    context.Courses.Add(course);
    await context.SaveChangesAsync(cancellationToken);

    CourseResponse created = await context.Courses
      .AsNoTracking()
      .Where(item => item.Id == course.Id)
      .Select(CourseResponse.Projection)
      .SingleAsync(cancellationToken);
    return OperationResult<CourseResponse>.Success(created);
  }
}
