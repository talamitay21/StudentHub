using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Commands;

/// <summary>
/// Updates a student. Fails with NotFound when no student has the given id, or Conflict when the email belongs to someone else.
/// </summary>
public sealed record UpdateStudentCommand(int Id, string Name, string? Address, string Email, DateTime? DateOfBirth, bool Active)
  : IRequest<OperationResult<StudentResponse>>;
