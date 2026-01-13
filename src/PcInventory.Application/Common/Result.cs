namespace PcInventory.Application.Common;

public sealed record Result
{
    public bool IsSuccess { get; }
    public string? Error { get; }
    public ErrorType ErrorType { get; }

    private Result(bool isSuccess, string? error, ErrorType errorType)
    {
        IsSuccess = isSuccess;
        Error = error;
        ErrorType = errorType;
    }

    public static Result Success() => new(true, null, ErrorType.None);
    public static Result Failure(string error, ErrorType errorType = ErrorType.Unexpected) => new(false, error, errorType);
    public static Result NotFound(string error = "Resource not found") => new(false, error, ErrorType.NotFound);
    public static Result ValidationError(string error) => new(false, error, ErrorType.Validation);
    public static Result Unauthorized(string error = "Unauthorized") => new(false, error, ErrorType.Unauthorized);
    public static Result Forbidden(string error = "Forbidden") => new(false, error, ErrorType.Forbidden);
    public static Result Conflict(string error) => new(false, error, ErrorType.Conflict);
}

public sealed record Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? Error { get; }
    public ErrorType ErrorType { get; }

    private Result(bool isSuccess, T? value, string? error, ErrorType errorType)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
        ErrorType = errorType;
    }

    public static Result<T> Success(T value) => new(true, value, null, ErrorType.None);
    public static Result<T> Failure(string error, ErrorType errorType = ErrorType.Unexpected) => new(false, default, error, errorType);
    public static Result<T> NotFound(string error = "Resource not found") => new(false, default, error, ErrorType.NotFound);
    public static Result<T> ValidationError(string error) => new(false, default, error, ErrorType.Validation);
    public static Result<T> Unauthorized(string error = "Unauthorized") => new(false, default, error, ErrorType.Unauthorized);
    public static Result<T> Forbidden(string error = "Forbidden") => new(false, default, error, ErrorType.Forbidden);
    public static Result<T> Conflict(string error) => new(false, default, error, ErrorType.Conflict);
}
