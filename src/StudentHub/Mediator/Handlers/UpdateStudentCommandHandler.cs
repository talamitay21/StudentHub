using StudentHub.Data;
using StudentHub.Mediator.Commands;
using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Handlers;

public sealed class UpdateStudentCommandHandler(DataContext context) : IRequestHandler<UpdateStudentCommand, StudentResponse?>
{
  public async Task<StudentResponse?> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
  {
    Student? student = await context.Students.FindAsync([request.Id], cancellationToken);
    if (student is null)
    {
      return null;
    }

    student.Name = request.Name;
    student.Address = request.Address;
    student.Email = request.Email;
    student.DateOfBirth = request.DateOfBirth;
    student.Active = request.Active;
    await context.SaveChangesAsync(cancellationToken);
    return StudentResponse.From(student);
  }
}
