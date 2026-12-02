using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Queries;

/// <summary>
/// Finds students by exact name. Names are not unique, so the result is a list.
/// </summary>
public sealed record GetStudentByNameQuery(string Name) : IRequest<IReadOnlyList<StudentResponse>>;
