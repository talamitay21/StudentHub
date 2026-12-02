using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Commands;

public sealed record UpdateCourseCommand(int Id, string Code, string Title, string? Description, int? TeacherId, int Capacity)
  : IRequest<OperationResult<CourseResponse>>;
