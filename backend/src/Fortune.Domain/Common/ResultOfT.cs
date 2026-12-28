namespace Fortune.Domain.Common;

/// <summary>
/// The outcome of a use case that returns a value: the value, or an expected <see cref="Common.Error"/>.
/// </summary>
public sealed class Result<TValue> : Result, IResultFactory<Result<TValue>>
{
    private readonly TValue? _value;

    private Result(TValue? value, Error? error)
        : base(error)
    {
        _value = value;
    }

    /// <summary>The value of a successful result. Reading it from a failed result is a bug, so it throws.</summary>
    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException($"A failed result has no value. Error: {Error!.Code}");

    public static implicit operator Result<TValue>(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new Result<TValue>(default, error);
    }

    static Result<TValue> IResultFactory<Result<TValue>>.Failure(Error error) => error;

    internal static Result<TValue> Ok(TValue value) => new(value, error: null);
}
