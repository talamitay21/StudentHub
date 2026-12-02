using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Commands;

public sealed record CreateCourseCommand(string Code, string Title, string? Description, int? TeacherId, int Capacity)
  : IRequest<OperationResult<CourseResponse>>;
