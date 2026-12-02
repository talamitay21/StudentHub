using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Queries;

public sealed record GetStudentByIdQuery(int Id) : IRequest<StudentResponse?>;
