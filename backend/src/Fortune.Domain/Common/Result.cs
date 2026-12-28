namespace Fortune.Domain.Common;

/// <summary>
/// The outcome of a use case that returns no value: success, or an expected <see cref="Common.Error"/>.
/// Exceptions are only for truly exceptional cases (coding standards section 6).
/// </summary>
public class Result : IResultFactory<Result>
{
    private protected Result(Error? error)
    {
        Error = error;
    }

    public bool IsSuccess => Error is null;

    public Error? Error { get; }

    public static Result Ok() => new(error: null);

    public static Result<TValue> Ok<TValue>(TValue value) => Result<TValue>.Ok(value);

    public static Result Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new Result(error);
    }

    public static implicit operator Result(Error error) => Failure(error);
}
