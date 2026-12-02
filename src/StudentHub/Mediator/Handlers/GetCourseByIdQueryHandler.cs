using StudentHub.Data;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class GetCourseByIdQueryHandler(DataContext context) : IRequestHandler<GetCourseByIdQuery, CourseResponse?>
{
  public async Task<CourseResponse?> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken) =>
    await context.Courses
      .AsNoTracking()
      .Where(course => course.Id == request.Id)
      .Select(CourseResponse.Projection)
      .FirstOrDefaultAsync(cancellationToken);
}
