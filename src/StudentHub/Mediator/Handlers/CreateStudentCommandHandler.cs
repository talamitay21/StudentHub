using StudentHub.Data;
using StudentHub.Mediator.Commands;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

public sealed class CreateStudentCommandHandler(DataContext context) : IRequestHandler<CreateStudentCommand, OperationResult<StudentResponse>>
{
  public async Task<OperationResult<StudentResponse>> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
  {
    bool emailTaken = await context.Users.AnyAsync(user => user.Email == request.Email, cancellationToken);
    if (emailTaken)
    {
      return OperationResult<StudentResponse>.Conflict($"A user with email '{request.Email}' already exists.");
    }

    // Students have no password, so they can be enrolled but cannot sign in until an admin sets one
    User student = new()
    {
      FullName = request.Name,
      Email = request.Email,
      Address = request.Address,
      DateOfBirth = request.DateOfBirth,
      Active = request.Active,
      Role = UserRole.Student,
      PasswordHash = string.Empty
    };
    context.Users.Add(student);
    await context.SaveChangesAsync(cancellationToken);
    return OperationResult<StudentResponse>.Success(StudentResponse.From(student));
  }
}
