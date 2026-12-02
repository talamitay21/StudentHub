using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Queries;

public sealed record GetEnrollmentsByCourseQuery(int CourseId) : IRequest<IReadOnlyList<EnrollmentResponse>>;
