using Fortune.Domain.Common;

namespace Fortune.Domain.Tests.Common;

public sealed class ResultTests
{
    private static readonly Error CardNotFound = Error.NotFound("tarot.card_not_found", "The card does not exist.");

    [Fact]
    public void Ok_WithoutValue_IsSuccessWithNoError()
    {
        var result = Result.Ok();

        result.IsSuccess.ShouldBeTrue();
        result.Error.ShouldBeNull();
    }

    [Fact]
    public void Ok_WithValue_ExposesValue()
    {
        var result = Result.Ok(42);

        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(42);
    }

    [Fact]
    public void ImplicitConversion_FromError_CreatesFailedResult()
    {
        Result result = CardNotFound;

        result.IsSuccess.ShouldBeFalse();
        result.Error.ShouldBe(CardNotFound);
    }

    [Fact]
    public void ImplicitConversion_FromErrorToResultOfT_CreatesFailedResult()
    {
        Result<int> result = CardNotFound;

        result.IsSuccess.ShouldBeFalse();
        result.Error.ShouldBe(CardNotFound);
    }

    [Fact]
    public void Value_OnFailedResult_ThrowsWithErrorCode()
    {
        Result<int> result = CardNotFound;

        var exception = Should.Throw<InvalidOperationException>(() => result.Value);

        exception.Message.ShouldContain("tarot.card_not_found");
    }

    [Fact]
    public void Failure_ThroughResultFactory_KeepsTheResultType()
    {
        var result = CreateFailure<Result<string>>(CardNotFound);

        result.ShouldBeOfType<Result<string>>();
        result.Error.ShouldBe(CardNotFound);
    }

    [Fact]
    public void FieldErrors_OnNonValidationError_IsEmpty()
    {
        CardNotFound.FieldErrors.ShouldBeEmpty();
    }

    private static TResult CreateFailure<TResult>(Error error)
        where TResult : Result, IResultFactory<TResult> => TResult.Failure(error);
}
