using System.ComponentModel.DataAnnotations;
using System.Reflection;
using Fortune.Domain.Common;
using Mediator;

namespace Fortune.ArchitectureTests;

/// <summary>
/// Rules that keep commands and queries inside the Mediator pipeline (docs/02-architecture.md, CQRS).
/// Breaking either rule compiles and runs, but silently skips the logging or validation behaviour.
/// </summary>
internal static class MessageRules
{
    private static readonly Type[] ResponseInterfaces = [typeof(IRequest<>), typeof(ICommand<>), typeof(IQuery<>)];

    /// <summary>
    /// The behaviours only apply to messages that return Result or Result&lt;T&gt;. Any other response type,
    /// including a message without a response (Unit) or a stream, would bypass them without an error.
    /// </summary>
    public static IReadOnlyList<string> FindMessagesNotReturningResult(IEnumerable<Type> types) =>
        types
            .Where(IsCommandOrQuery)
            .Where(type => !ResponseTypesOf(type).Any(IsResult))
            .Select(type => $"{type.FullName} must return Result or Result<T>")
            .ToList();

    /// <summary>
    /// On a positional record, [Required] without the "property:" target lands on the constructor parameter,
    /// where the DataAnnotations validator never looks.
    /// </summary>
    public static IReadOnlyList<string> FindValidationAttributesOnRecordParameters(IEnumerable<Type> types) =>
        types
            .Where(IsRecord)
            .SelectMany(type => type.GetConstructors(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                .SelectMany(constructor => constructor.GetParameters())
                .Where(parameter => type.GetProperty(parameter.Name!) is not null)
                .Where(parameter => parameter.GetCustomAttributes<ValidationAttribute>(inherit: true).Any())
                .Select(parameter => $"{type.FullName}.{parameter.Name} has a validation attribute without the \"property:\" target"))
            .Distinct(StringComparer.Ordinal)
            .ToList();

    private static bool IsCommandOrQuery(Type type) =>
        type is { IsClass: true, IsAbstract: false } or { IsValueType: true }
        && (typeof(IBaseRequest).IsAssignableFrom(type)
            || typeof(IBaseCommand).IsAssignableFrom(type)
            || typeof(IBaseQuery).IsAssignableFrom(type)
            || typeof(IStreamMessage).IsAssignableFrom(type));

    private static IEnumerable<Type> ResponseTypesOf(Type type) =>
        type.GetInterfaces()
            .Where(contract => contract.IsGenericType && ResponseInterfaces.Contains(contract.GetGenericTypeDefinition()))
            .Select(contract => contract.GetGenericArguments()[0]);

    private static bool IsResult(Type response) =>
        response == typeof(Result) || (response.IsGenericType && response.GetGenericTypeDefinition() == typeof(Result<>));

    // The compiler gives every record a hidden <Clone>$ method; no other type has one.
    private static bool IsRecord(Type type) => type.GetMethod("<Clone>$") is not null;
}
