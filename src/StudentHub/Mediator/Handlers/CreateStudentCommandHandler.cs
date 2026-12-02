using StudentHub.Data;
using StudentHub.Mediator.Commands;
using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Handlers;

public sealed class CreateStudentCommandHandler(DataContext context) : IRequestHandler<CreateStudentCommand, StudentResponse>
{
  public async Task<StudentResponse> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
  {
    Student student = new()
    {
      Name = request.Name,
      Address = request.Address,
      Email = request.Email,
      DateOfBirth = request.DateOfBirth,
      Active = request.Active
    };
    context.Students.Add(student);
    await context.SaveChangesAsync(cancellationToken);
    return StudentResponse.From(student);
  }
}
