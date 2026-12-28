using Fortune.Application.Common.Behaviors;
using Fortune.Domain.Common;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Time.Testing;

namespace Fortune.Application.Tests.Common.Behaviors;

public sealed class LoggingBehaviorTests
{
    private readonly FakeLogger<LoggingBehavior<DrawSampleCardsCommand, Result<int>>> _logger = new();
    private readonly FakeTimeProvider _time = new();

    [Fact]
    public async Task Handle_Success_LogsInformationWithMessageNameAndDuration()
    {
        var behavior = new LoggingBehavior<DrawSampleCardsCommand, Result<int>>(_logger, _time);

        await behavior.Handle(new DrawSampleCardsCommand("Q", 1), TakesTwoSeconds(Result.Ok(1)), TestContext.Current.CancellationToken);

        var record = _logger.LatestRecord;
        record.Level.ShouldBe(LogLevel.Information);
        record.Message.ShouldBe("DrawSampleCardsCommand succeeded in 2000 ms");
    }

    [Fact]
    public async Task Handle_Failure_LogsWarningWithErrorCode()
    {
        var behavior = new LoggingBehavior<DrawSampleCardsCommand, Result<int>>(_logger, _time);
        Result<int> failure = Error.NotFound("tarot.card_not_found", "The card does not exist.");

        await behavior.Handle(new DrawSampleCardsCommand("Q", 1), TakesTwoSeconds(failure), TestContext.Current.CancellationToken);

        var record = _logger.LatestRecord;
        record.Level.ShouldBe(LogLevel.Warning);
        record.Message.ShouldBe("DrawSampleCardsCommand failed with tarot.card_not_found in 2000 ms");
    }

    [Fact]
    public async Task Handle_Always_DoesNotLogMessageContent()
    {
        var behavior = new LoggingBehavior<DrawSampleCardsCommand, Result<int>>(_logger, _time);

        await behavior.Handle(new DrawSampleCardsCommand("my secret question", 1), TakesTwoSeconds(Result.Ok(1)), TestContext.Current.CancellationToken);

        _logger.Collector.GetSnapshot().ShouldAllBe(record => !record.Message.Contains("my secret question"));
    }

    private Mediator.MessageHandlerDelegate<DrawSampleCardsCommand, Result<int>> TakesTwoSeconds(Result<int> response) =>
        (_, _) =>
        {
            _time.Advance(TimeSpan.FromSeconds(2));
            return ValueTask.FromResult(response);
        };
}
