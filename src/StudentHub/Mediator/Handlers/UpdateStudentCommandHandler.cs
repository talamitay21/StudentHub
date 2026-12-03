using StudentHub.Data;
using StudentHub.Mediator.Commands;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class UpdateStudentCommandHandler(DataContext context) : IRequestHandler<UpdateStudentCommand, OperationResult<StudentResponse>>
{
  public async Task<OperationResult<StudentResponse>> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
  {
    User? student = await context.Users.FirstOrDefaultAsync(
      user => user.Id == request.Id && user.Role == UserRole.Student, cancellationToken);
    if (student is null)
    {
      return OperationResult<StudentResponse>.NotFound($"Student {request.Id} was not found.");
    }

    bool emailTaken = await context.Users.AnyAsync(
      user => user.Email == request.Email && user.Id != request.Id, cancellationToken);
    if (emailTaken)
    {
      return OperationResult<StudentResponse>.Conflict($"A user with email '{request.Email}' already exists.");
    }

    student.FullName = request.Name;
    student.Address = request.Address;
    student.Email = request.Email;
    student.DateOfBirth = request.DateOfBirth;
    student.Active = request.Active;
    await context.SaveChangesAsync(cancellationToken);
    return OperationResult<StudentResponse>.Success(StudentResponse.From(student));
  }
}
