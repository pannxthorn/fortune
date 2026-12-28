using Fortune.Infrastructure.Persistence;

namespace Fortune.ArchitectureTests;

public sealed class ModuleSchemasTests
{
    [Theory]
    [InlineData("Fortune.Domain.Divination.Tarot", ModuleSchemas.Divination)]
    [InlineData("Fortune.Application.Membership", ModuleSchemas.Membership)]
    [InlineData("Fortune.Infrastructure.Billing.Stripe", ModuleSchemas.Billing)]
    [InlineData("Fortune.Application.Notifications.DailyLuckyColor", ModuleSchemas.Notifications)]
    [InlineData("Fortune.Application.Persistence", null)]
    [InlineData(null, null)]
    public void ForNamespace_ReturnsSchemaOfModuleSegment(string? typeNamespace, string? expected)
    {
        var schema = ModuleSchemas.ForNamespace(typeNamespace);

        schema.ShouldBe(expected);
    }
}
