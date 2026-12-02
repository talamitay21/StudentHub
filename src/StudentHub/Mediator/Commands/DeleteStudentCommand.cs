using MediatR;

namespace StudentHub.Mediator.Commands;

/// <summary>
/// Deletes a student. The result is false when no student has the given id.
/// </summary>
public sealed record DeleteStudentCommand(int Id) : IRequest<bool>;
