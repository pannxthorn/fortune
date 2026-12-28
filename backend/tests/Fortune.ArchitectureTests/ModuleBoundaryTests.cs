using Fortune.ArchitectureTests.Samples.Divination;
using Mono.Cecil;

namespace Fortune.ArchitectureTests;

public sealed class ModuleBoundaryTests
{
    private static readonly string[] SourceAssemblies =
    [
        "Fortune.Domain.dll",
        "Fortune.Application.dll",
        "Fortune.Infrastructure.dll",
        "Fortune.Api.dll",
        "Fortune.Worker.dll",
    ];

    [Fact]
    public void SourceAssemblies_DoNotCrossModuleBoundaries()
    {
        var violations = new List<string>();

        foreach (var fileName in SourceAssemblies)
        {
            using var module = ModuleDefinition.ReadModule(Path.Combine(AppContext.BaseDirectory, fileName));
            violations.AddRange(ModuleBoundaryRules.FindViolations(module.Types));
        }

        violations.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(typeof(UsesOwnEntity))]
    [InlineData(typeof(UsesMembershipContract))]
    [InlineData(typeof(QueriesOwnSchema))]
    public void FindViolations_SameModuleOrContract_IsAllowed(Type sample)
    {
        var violations = FindViolationsIn(sample);

        violations.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(typeof(UsesMembershipEntity), "uses Fortune.ArchitectureTests.Samples.Membership.SampleMember")]
    [InlineData(typeof(UsesMembershipEntityInsideMethod), "uses Fortune.ArchitectureTests.Samples.Membership.SampleMember")]
    [InlineData(typeof(QueriesMembershipSchema), "queries schema membership")]
    public void FindViolations_OtherModuleEntityOrSchema_IsReported(Type sample, string expected)
    {
        var violations = FindViolationsIn(sample);

        violations.ShouldContain(violation => violation.Contains(expected, StringComparison.Ordinal));
    }

    private static IReadOnlyList<string> FindViolationsIn(Type sample)
    {
        using var module = ModuleDefinition.ReadModule(sample.Assembly.Location);
        var type = module.GetType(sample.FullName);

        return ModuleBoundaryRules.FindViolations([type]);
    }
}
