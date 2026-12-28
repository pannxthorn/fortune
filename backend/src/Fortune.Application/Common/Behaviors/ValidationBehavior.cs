using System.ComponentModel.DataAnnotations;
using Fortune.Domain.Common;
using Mediator;

namespace Fortune.Application.Common.Behaviors;

/// <summary>
/// Checks the DataAnnotations attributes and <see cref="IValidatableObject"/> rules of a command or query
/// before its handler runs. An invalid message never reaches the handler; it returns a validation error instead.
/// </summary>
public sealed class ValidationBehavior<TMessage, TResponse> : IPipelineBehavior<TMessage, TResponse>
    where TMessage : notnull, IMessage
    where TResponse : Result, IResultFactory<TResponse>
{
    public const string ErrorCode = "validation_failed";

    public ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);

        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(message, new ValidationContext(message), results, validateAllProperties: true);
        if (isValid)
        {
            return next(message, cancellationToken);
        }

        var error = Error.Validation(ErrorCode, "One or more fields are invalid.", GroupByField(results));
        return ValueTask.FromResult(TResponse.Failure(error));
    }

    private static Dictionary<string, string[]> GroupByField(IEnumerable<ValidationResult> results) =>
        results
            .SelectMany(result => FieldsOf(result).Select(field => (Field: field, Message: result.ErrorMessage ?? string.Empty)))
            .GroupBy(entry => entry.Field, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Select(entry => entry.Message).ToArray(), StringComparer.Ordinal);

    // A rule from IValidatableObject may name no field; its message is then reported under an empty key.
    private static IEnumerable<string> FieldsOf(ValidationResult result) =>
        result.MemberNames.Any() ? result.MemberNames : [string.Empty];
}
