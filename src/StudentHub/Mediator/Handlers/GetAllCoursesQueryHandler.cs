using StudentHub.Data;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class GetAllCoursesQueryHandler(DataContext context) : IRequestHandler<GetAllCoursesQuery, IReadOnlyList<CourseResponse>>
{
  public async Task<IReadOnlyList<CourseResponse>> Handle(GetAllCoursesQuery request, CancellationToken cancellationToken) =>
    await context.Courses
      .AsNoTracking()
      .OrderBy(course => course.Code)
      .Select(CourseResponse.Projection)
      .ToListAsync(cancellationToken);
}
