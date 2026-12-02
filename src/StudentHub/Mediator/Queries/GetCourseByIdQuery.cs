using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Queries;

public sealed record GetCourseByIdQuery(int Id) : IRequest<CourseResponse?>;
