using MediatR;

namespace StudentHub.Mediator.Commands;

public sealed record DeleteCourseCommand(int Id) : IRequest<bool>;
