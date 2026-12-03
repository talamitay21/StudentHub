using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Queries;

public sealed record GetEnrollmentsByStudentQuery(int StudentId) : IRequest<IReadOnlyList<EnrollmentResponse>>;
