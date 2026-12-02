using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Queries;

public sealed record GetAllCoursesQuery : IRequest<IReadOnlyList<CourseResponse>>;
