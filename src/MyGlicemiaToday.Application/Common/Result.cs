namespace MyGlicemiaToday.Application.Common;

public enum ErrorType
{
    Validation = 1,
    NotFound = 2
}

public sealed record Error(string Message, ErrorType Type = ErrorType.Validation);

public sealed class Result<T>
{
    private Result(T? value, Error? error)
    {
        Value = value;
        Error = error;
    }

    public bool IsSuccess => Error is null;
    public T? Value { get; }
    public Error? Error { get; }

    public static Result<T> Success(T value) => new(value, null);
    public static Result<T> Failure(string message, ErrorType type = ErrorType.Validation) => new(default, new Error(message, type));
}
