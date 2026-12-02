using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Queries;

public sealed record GetAllStudentsQuery : IRequest<IReadOnlyList<StudentResponse>>;
