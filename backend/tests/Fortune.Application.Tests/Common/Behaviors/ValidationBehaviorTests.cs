using Fortune.Application.Common.Behaviors;
using Fortune.Domain.Common;

namespace Fortune.Application.Tests.Common.Behaviors;

public sealed class ValidationBehaviorTests
{
    private readonly ValidationBehavior<DrawSampleCardsCommand, Result<int>> _behavior = new();

    [Fact]
    public async Task Handle_ValidMessage_CallsNextHandler()
    {
        var command = new DrawSampleCardsCommand("Will it rain?", CardCount: 3);
        var handler = new DrawSampleCardsHandler();

        var result = await _behavior.Handle(command, handler.Handle, TestContext.Current.CancellationToken);

        result.Value.ShouldBe(3);
        handler.Calls.ShouldBe(1);
    }

    [Fact]
    public async Task Handle_InvalidMessage_ReturnsValidationErrorWithoutCallingHandler()
    {
        var command = new DrawSampleCardsCommand(Question: null, CardCount: 5);
        var handler = new DrawSampleCardsHandler();

        var result = await _behavior.Handle(command, handler.Handle, TestContext.Current.CancellationToken);

        handler.Calls.ShouldBe(0);
        var error = result.Error.ShouldNotBeNull();
        error.Type.ShouldBe(ErrorType.Validation);
        error.Code.ShouldBe("validation_failed");
        error.FieldErrors.Keys.ShouldBe(["Question", "CardCount"], ignoreOrder: true);
    }

    [Fact]
    public async Task Handle_ValidatableObjectRuleBroken_ReportsTheField()
    {
        var behavior = new ValidationBehavior<SaveSampleBirthTimeCommand, Result>();
        var command = new SaveSampleBirthTimeCommand(BirthTime: null, IsBirthTimeKnown: true);
        var handler = new SaveSampleBirthTimeHandler();

        var result = await behavior.Handle(command, handler.Handle, TestContext.Current.CancellationToken);

        var error = result.Error.ShouldNotBeNull();
        error.FieldErrors["BirthTime"].ShouldBe(["Birth time is required when it is known."]);
    }
}
