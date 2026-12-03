using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Queries;

/// <summary>
/// One page of users from dbo.usp_SearchUsers. Search is a name prefix; role is optional.
/// </summary>
public sealed record GetUsersPageQuery(UserRole? Role, string? Search, int Page, int PageSize) : IRequest<PagedResult<UserResponse>>;
