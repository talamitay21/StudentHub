using StudentHub.Data;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class GetEnrollmentsByCourseQueryHandler(DataContext context)
  : IRequestHandler<GetEnrollmentsByCourseQuery, IReadOnlyList<EnrollmentResponse>>
{
  public async Task<IReadOnlyList<EnrollmentResponse>> Handle(GetEnrollmentsByCourseQuery request, CancellationToken cancellationToken) =>
    await context.Enrollments
      .AsNoTracking()
      .Where(enrollment => enrollment.CourseId == request.CourseId)
      .OrderBy(enrollment => enrollment.Student.FullName)
      .Select(EnrollmentResponse.Projection)
      .ToListAsync(cancellationToken);
}
