using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Commands;

public sealed record EnrollStudentCommand(int StudentId, int CourseId) : IRequest<OperationResult<EnrollmentResponse>>;
