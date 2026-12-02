using MediatR;

namespace StudentHub.Mediator.Commands;

public sealed record UnenrollStudentCommand(int StudentId, int CourseId) : IRequest<bool>;
