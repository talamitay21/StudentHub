using MediatR;

namespace StudentHub.Mediator.Commands;

/// <summary>
/// Deletes a student. Fails with NotFound for an unknown id, or Conflict while the student is still enrolled in a course.
/// </summary>
public sealed record DeleteStudentCommand(int Id) : IRequest<OperationResult<bool>>;
