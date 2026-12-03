using StudentHub.Mediator;
using Microsoft.AspNetCore.Http.HttpResults;

namespace StudentHub.Endpoints;

/// <summary>
/// Maps a command outcome to an HTTP result: 200 with the value, or an RFC 9457 problem with 400, 404 or 409
/// </summary>
public static class OperationResultHttp
{
  public static Results<Ok<T>, ProblemHttpResult> ToHttpResult<T>(this OperationResult<T> result) =>
    result.Status == OperationStatus.Success
      ? TypedResults.Ok(result.Value!)
      : TypedResults.Problem(detail: result.Error, statusCode: result.Status switch
      {
        OperationStatus.NotFound => StatusCodes.Status404NotFound,
        OperationStatus.Conflict => StatusCodes.Status409Conflict,
        OperationStatus.Unauthorized => StatusCodes.Status401Unauthorized,
        _ => StatusCodes.Status400BadRequest
      });

  /// <summary>Maps a failed outcome to its problem response (used where the success value is not returned)</summary>
  public static ProblemHttpResult ToProblem<T>(this OperationResult<T> result) =>
    TypedResults.Problem(detail: result.Error, statusCode: result.Status switch
    {
      OperationStatus.NotFound => StatusCodes.Status404NotFound,
      OperationStatus.Conflict => StatusCodes.Status409Conflict,
      OperationStatus.Unauthorized => StatusCodes.Status401Unauthorized,
      _ => StatusCodes.Status400BadRequest
    });
}
