using StudentHub.Data;
using StudentHub.Mediator.Commands;
using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Handlers;

public sealed class DeleteCourseCommandHandler(DataContext context) : IRequestHandler<DeleteCourseCommand, bool>
{
  public async Task<bool> Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
  {
    Course? course = await context.Courses.FindAsync([request.Id], cancellationToken);
    if (course is null)
    {
      return false;
    }

    // Enrollments of the course are removed by the cascade delete configured in DataContext
    context.Courses.Remove(course);
    await context.SaveChangesAsync(cancellationToken);
    return true;
  }
}
