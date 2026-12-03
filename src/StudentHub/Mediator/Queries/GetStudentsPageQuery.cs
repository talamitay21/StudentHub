using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Queries;

/// <summary>
/// One page of students. Search is a name prefix; null or empty means no filter.
/// </summary>
public sealed record GetStudentsPageQuery(string? Search, int Page, int PageSize) : IRequest<PagedResult<StudentResponse>>;
