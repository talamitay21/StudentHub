using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Commands;

public sealed record CreateStudentCommand(string Name, string? Address, string Email, DateTime? DateOfBirth, bool Active)
  : IRequest<OperationResult<StudentResponse>>;
