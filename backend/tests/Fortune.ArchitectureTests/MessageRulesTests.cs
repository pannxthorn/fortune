using System.Reflection;
using Fortune.Api;
using Fortune.Application;
using Fortune.ArchitectureTests.Samples.Messages;
using Fortune.Domain.Common;

namespace Fortune.ArchitectureTests;

public sealed class MessageRulesTests
{
    private static readonly Assembly[] SourceAssemblies =
    [
        typeof(Result).Assembly,
        typeof(ApplicationAssembly).Assembly,
        typeof(ApiPipeline).Assembly,
    ];

    private static IEnumerable<Type> SourceTypes => SourceAssemblies.SelectMany(assembly => assembly.GetTypes());

    [Fact]
    public void SourceAssemblies_EveryCommandAndQueryReturnsResult()
    {
        var violations = MessageRules.FindMessagesNotReturningResult(SourceTypes);

        violations.ShouldBeEmpty();
    }

    [Fact]
    public void SourceAssemblies_ValidationAttributesOnRecordsTargetProperties()
    {
        var violations = MessageRules.FindValidationAttributesOnRecordParameters(SourceTypes);

        violations.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(typeof(ReturnsResultQuery))]
    [InlineData(typeof(ReturnsResultOfTCommand))]
    public void FindMessagesNotReturningResult_ResultResponse_IsAllowed(Type sample)
    {
        var violations = MessageRules.FindMessagesNotReturningResult([sample]);

        violations.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(typeof(ReturnsIntQuery))]
    [InlineData(typeof(ReturnsNothingCommand))]
    [InlineData(typeof(StreamsResultsQuery))]
    public void FindMessagesNotReturningResult_OtherResponse_IsReported(Type sample)
    {
        var violations = MessageRules.FindMessagesNotReturningResult([sample]);

        violations.ShouldBe([$"{sample.FullName} must return Result or Result<T>"]);
    }

    [Fact]
    public void FindValidationAttributesOnRecordParameters_PropertyTarget_IsAllowed()
    {
        var violations = MessageRules.FindValidationAttributesOnRecordParameters([typeof(ReturnsResultOfTCommand)]);

        violations.ShouldBeEmpty();
    }

    [Fact]
    public void FindValidationAttributesOnRecordParameters_ParameterTarget_IsReported()
    {
        var violations = MessageRules.FindValidationAttributesOnRecordParameters([typeof(ValidatesParameterCommand)]);

        violations.ShouldBe([$"{typeof(ValidatesParameterCommand).FullName}.CardCount has a validation attribute without the \"property:\" target"]);
    }
}
