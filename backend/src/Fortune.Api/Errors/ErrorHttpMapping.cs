using System.Text.Json;
using Fortune.Domain.Common;

namespace Fortune.Api.Errors;

/// <summary>
/// Turns the <see cref="Result"/> of a handler into an HTTP response.
/// Every failure becomes ProblemDetails (RFC 9457) with a "code" extension that clients can translate.
/// </summary>
public static class ErrorHttpMapping
{
    public const string CodeExtension = "code";

    public static IResult ToHttpResult(this Result result)
    {
        ArgumentNullException.ThrowIfNull(result);

        return result.Error is { } error ? error.ToProblem() : TypedResults.NoContent();
    }

    public static IResult ToHttpResult<TValue>(this Result<TValue> result)
    {
        ArgumentNullException.ThrowIfNull(result);

        return result.Error is { } error ? error.ToProblem() : TypedResults.Ok(result.Value);
    }

    public static IResult ToProblem(this Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        var extensions = new Dictionary<string, object?>(StringComparer.Ordinal) { [CodeExtension] = error.Code };
        if (error.Type == ErrorType.Validation)
        {
            return TypedResults.ValidationProblem(CamelCaseKeys(error.FieldErrors), error.Message, extensions: extensions);
        }

        return TypedResults.Problem(error.Message, statusCode: StatusCodeOf(error.Type), extensions: extensions);
    }

    public static int StatusCodeOf(ErrorType type) => type switch
    {
        ErrorType.Validation => StatusCodes.Status400BadRequest,
        ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
        ErrorType.Forbidden => StatusCodes.Status403Forbidden,
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, message: null),
    };

    // Field names come from C# properties (BirthDate); JSON clients see them as birthDate.
    private static Dictionary<string, string[]> CamelCaseKeys(IReadOnlyDictionary<string, string[]> fieldErrors) =>
        fieldErrors.ToDictionary(
            pair => JsonNamingPolicy.CamelCase.ConvertName(pair.Key),
            pair => pair.Value,
            StringComparer.Ordinal);
}
