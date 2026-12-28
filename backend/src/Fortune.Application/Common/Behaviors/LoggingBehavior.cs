using Fortune.Domain.Common;
using Mediator;
using Microsoft.Extensions.Logging;

namespace Fortune.Application.Common.Behaviors;

/// <summary>
/// Logs which command or query ran, how long it took, and the error code when it failed.
/// The message itself is never logged, because it can hold personal data such as a birth date.
/// Exceptions are not caught here; the API's global exception handler logs them.
/// </summary>
public sealed partial class LoggingBehavior<TMessage, TResponse>(
    ILogger<LoggingBehavior<TMessage, TResponse>> logger,
    TimeProvider timeProvider) : IPipelineBehavior<TMessage, TResponse>
    where TMessage : notnull, IMessage
    where TResponse : Result
{
    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);

        var startedAt = timeProvider.GetTimestamp();
        var response = await next(message, cancellationToken);
        var elapsedMilliseconds = timeProvider.GetElapsedTime(startedAt).TotalMilliseconds;

        if (response.Error is { } error)
        {
            LogFailed(typeof(TMessage).Name, error.Code, elapsedMilliseconds);
        }
        else
        {
            LogSucceeded(typeof(TMessage).Name, elapsedMilliseconds);
        }

        return response;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "{MessageName} succeeded in {ElapsedMilliseconds:0} ms")]
    private partial void LogSucceeded(string messageName, double elapsedMilliseconds);

    [LoggerMessage(Level = LogLevel.Warning, Message = "{MessageName} failed with {ErrorCode} in {ElapsedMilliseconds:0} ms")]
    private partial void LogFailed(string messageName, string errorCode, double elapsedMilliseconds);
}
