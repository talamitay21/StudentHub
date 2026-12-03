using StudentHub.Data;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class GetEnrollmentsByStudentQueryHandler(DataContext context)
  : IRequestHandler<GetEnrollmentsByStudentQuery, IReadOnlyList<EnrollmentResponse>>
{
  public async Task<IReadOnlyList<EnrollmentResponse>> Handle(GetEnrollmentsByStudentQuery request, CancellationToken cancellationToken) =>
    await context.Enrollments
      .AsNoTracking()
      .Where(enrollment => enrollment.StudentId == request.StudentId)
      .OrderBy(enrollment => enrollment.Course.Code)
      .Select(EnrollmentResponse.Projection)
      .ToListAsync(cancellationToken);
}
