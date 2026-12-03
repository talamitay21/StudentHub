using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using StudentHub.Data;
using StudentHub.Mediator.Queries;
using StudentHub.Models;
using MediatR;

namespace StudentHub.Mediator.Handlers;

/// <summary>
/// Pages users through the dbo.usp_SearchUsers stored procedure, which runs the count and the page in the database.
/// </summary>
public sealed class GetUsersPageQueryHandler(DataContext context) : IRequestHandler<GetUsersPageQuery, PagedResult<UserResponse>>
{
  public async Task<PagedResult<UserResponse>> Handle(GetUsersPageQuery request, CancellationToken cancellationToken)
  {
    int pageSize = Math.Clamp(request.PageSize, 1, 100);
    int page = Math.Max(1, request.Page);

    DbConnection connection = context.Database.GetDbConnection();
    if (connection.State != ConnectionState.Open)
    {
      await connection.OpenAsync(cancellationToken);
    }

    await using SqlCommand command = new("dbo.usp_SearchUsers", (SqlConnection)connection) { CommandType = CommandType.StoredProcedure };
    command.Parameters.Add(new SqlParameter("@Role", SqlDbType.NVarChar, 20) { Value = (object?)request.Role?.ToString() ?? DBNull.Value });
    command.Parameters.Add(new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = (object?)request.Search ?? DBNull.Value });
    command.Parameters.Add(new SqlParameter("@Page", SqlDbType.Int) { Value = page });
    command.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = pageSize });
    SqlParameter total = new("@TotalCount", SqlDbType.Int) { Direction = ParameterDirection.Output };
    command.Parameters.Add(total);

    List<UserResponse> items = [];
    await using (SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken))
    {
      while (await reader.ReadAsync(cancellationToken))
      {
        items.Add(new UserResponse(
          reader.GetInt32(0),
          reader.GetString(1),
          reader.GetString(2),
          Enum.Parse<UserRole>(reader.GetString(3))));
      }
    }

    return new PagedResult<UserResponse>(items, (int)total.Value!, page, pageSize);
  }
}
