namespace Fortune.Domain.Common;

/// <summary>
/// An expected failure, such as "not found" or "invalid input".
/// <see cref="Code"/> is stable, so clients can translate it; <see cref="Message"/> is English text for developers.
/// </summary>
public sealed record Error
{
    private Error(ErrorType type, string code, string message, IReadOnlyDictionary<string, string[]> fieldErrors)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        Type = type;
        Code = code;
        Message = message;
        FieldErrors = fieldErrors;
    }

    public ErrorType Type { get; }

    public string Code { get; }

    public string Message { get; }

    /// <summary>Messages per input field. Empty unless <see cref="Type"/> is <see cref="ErrorType.Validation"/>.</summary>
    public IReadOnlyDictionary<string, string[]> FieldErrors { get; }

    public static Error Validation(string code, string message, IReadOnlyDictionary<string, string[]> fieldErrors) =>
        new(ErrorType.Validation, code, message, fieldErrors);

    public static Error Unauthorized(string code, string message) => new(ErrorType.Unauthorized, code, message, NoFieldErrors);

    public static Error Forbidden(string code, string message) => new(ErrorType.Forbidden, code, message, NoFieldErrors);

    public static Error NotFound(string code, string message) => new(ErrorType.NotFound, code, message, NoFieldErrors);

    public static Error Conflict(string code, string message) => new(ErrorType.Conflict, code, message, NoFieldErrors);

    private static readonly IReadOnlyDictionary<string, string[]> NoFieldErrors = new Dictionary<string, string[]>(StringComparer.Ordinal);
}
