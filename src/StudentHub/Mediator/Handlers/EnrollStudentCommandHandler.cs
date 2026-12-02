using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using StudentHub.Data;
using StudentHub.Mediator.Commands;
using StudentHub.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Mediator.Handlers;

/// <summary>
/// Enrolls a student through the dbo.usp_EnrollStudent stored procedure, which applies the business rules
/// and locks the course while checking its capacity.
/// </summary>
public sealed class EnrollStudentCommandHandler(DataContext context) : IRequestHandler<EnrollStudentCommand, OperationResult<EnrollmentResponse>>
{
  public async Task<OperationResult<EnrollmentResponse>> Handle(EnrollStudentCommand request, CancellationToken cancellationToken)
  {
    DbConnection connection = context.Database.GetDbConnection();
    if (connection.State != ConnectionState.Open)
    {
      await connection.OpenAsync(cancellationToken);
    }

    await using SqlCommand command = new("dbo.usp_EnrollStudent", (SqlConnection)connection) { CommandType = CommandType.StoredProcedure };
    command.Parameters.Add(new SqlParameter("@StudentId", SqlDbType.Int) { Value = request.StudentId });
    command.Parameters.Add(new SqlParameter("@CourseId", SqlDbType.Int) { Value = request.CourseId });
    SqlParameter enrollmentId = new("@EnrollmentId", SqlDbType.Int) { Direction = ParameterDirection.Output };
    SqlParameter resultCode = new("@ResultCode", SqlDbType.Int) { Direction = ParameterDirection.Output };
    command.Parameters.Add(enrollmentId);
    command.Parameters.Add(resultCode);

    await command.ExecuteNonQueryAsync(cancellationToken);

    switch ((int)resultCode.Value!)
    {
      case 0:
        int id = (int)enrollmentId.Value!;
        EnrollmentResponse created = await context.Enrollments
          .AsNoTracking()
          .Where(item => item.Id == id)
          .Select(EnrollmentResponse.Projection)
          .SingleAsync(cancellationToken);
        return OperationResult<EnrollmentResponse>.Success(created);
      case 1:
        return OperationResult<EnrollmentResponse>.NotFound($"Student {request.StudentId} does not exist.");
      case 2:
        return OperationResult<EnrollmentResponse>.NotFound($"Course {request.CourseId} does not exist.");
      case 3:
        return OperationResult<EnrollmentResponse>.Conflict("The student is already enrolled in this course.");
      default:
        return OperationResult<EnrollmentResponse>.Conflict("The course is full.");
    }
  }
}
