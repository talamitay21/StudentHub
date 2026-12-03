namespace StudentHub.Mediator;

public enum OperationStatus
{
  Success,
  NotFound,
  Conflict,
  Invalid,
  Unauthorized
}

/// <summary>
/// Outcome of a command that can fail for a business reason. Endpoints map the status to an HTTP result.
/// </summary>
public sealed record OperationResult<T>(OperationStatus Status, T? Value = default, string? Error = null)
{
  public static OperationResult<T> Success(T value) => new(OperationStatus.Success, value);

  public static OperationResult<T> NotFound(string error) => new(OperationStatus.NotFound, default, error);

  public static OperationResult<T> Conflict(string error) => new(OperationStatus.Conflict, default, error);

  public static OperationResult<T> Invalid(string error) => new(OperationStatus.Invalid, default, error);

  public static OperationResult<T> Unauthorized(string error) => new(OperationStatus.Unauthorized, default, error);
}
