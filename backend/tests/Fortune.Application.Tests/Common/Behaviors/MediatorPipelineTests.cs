using Fortune.Application.Common.Behaviors;
using Fortune.Domain.Common;
using Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace Fortune.Application.Tests.Common.Behaviors;

/// <summary>
/// Sends messages through a generated Mediator with the same behaviours, in the same order, as the API.
/// </summary>
public sealed class MediatorPipelineTests : IAsyncDisposable
{
    private readonly ServiceProvider _provider;

    public MediatorPipelineTests()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(TimeProvider.System);
        services.AddMediator((MediatorOptions options) =>
        {
            options.ServiceLifetime = ServiceLifetime.Scoped;
            options.PipelineBehaviors = [typeof(LoggingBehavior<,>), typeof(ValidationBehavior<,>)];
        });
        _provider = services.BuildServiceProvider(validateScopes: true);
    }

    [Fact]
    public async Task Send_ValidCommand_ReachesHandler()
    {
        await using var scope = _provider.CreateAsyncScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var result = await mediator.Send(new DrawSampleCardsCommand("Will it rain?", 3), TestContext.Current.CancellationToken);

        result.Value.ShouldBe(3);
    }

    [Fact]
    public async Task Send_InvalidCommand_StopsAtValidation()
    {
        await using var scope = _provider.CreateAsyncScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var result = await mediator.Send(new DrawSampleCardsCommand(Question: null, 3), TestContext.Current.CancellationToken);

        result.Error.ShouldNotBeNull().Type.ShouldBe(ErrorType.Validation);
        scope.ServiceProvider.GetRequiredService<DrawSampleCardsHandler>().Calls.ShouldBe(0);
    }

    public ValueTask DisposeAsync() => _provider.DisposeAsync();
}
