namespace Fortune.Domain.Common;

/// <summary>
/// The kind of expected failure. The API maps each kind to one HTTP status code.
/// </summary>
public enum ErrorType
{
    Validation,
    Unauthorized,
    Forbidden,
    NotFound,
    Conflict,
}
