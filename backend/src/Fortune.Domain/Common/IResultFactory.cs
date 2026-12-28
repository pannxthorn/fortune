namespace Fortune.Domain.Common;

/// <summary>
/// Lets generic code, such as a pipeline behaviour, create a failed <see cref="Result"/> or
/// <see cref="Result{TValue}"/> without knowing which of the two it returns.
/// </summary>
public interface IResultFactory<out TSelf>
    where TSelf : Result
{
    static abstract TSelf Failure(Error error);
}
