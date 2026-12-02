using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Commands;

/// <summary>
/// Updates a student. The result is null when no student has the given id.
/// </summary>
public sealed record UpdateStudentCommand(int Id, string Name, string? Address, string Email, DateTime? DateOfBirth, bool Active)
  : IRequest<StudentResponse?>;
