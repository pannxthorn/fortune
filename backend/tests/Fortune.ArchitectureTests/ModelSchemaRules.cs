using Fortune.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Fortune.ArchitectureTests;

/// <summary>
/// Every table lives in a module schema, and an entity of one module never maps to another module's schema.
/// </summary>
internal static class ModelSchemaRules
{
    public static IReadOnlyList<string> FindViolations(IModel model)
    {
        var violations = new List<string>();
        foreach (var entityType in model.GetEntityTypes().Where(entityType => !entityType.IsOwned()))
        {
            var schema = entityType.GetSchema();
            var module = ModuleSchemas.ForType(entityType.ClrType);

            if (schema is null || !ModuleSchemas.All.Contains(schema, StringComparer.Ordinal))
            {
                violations.Add($"{entityType.ClrType.FullName} is not in a module schema (schema: {schema ?? "none"})");
            }
            else if (module is not null && !string.Equals(module, schema, StringComparison.Ordinal))
            {
                violations.Add($"{entityType.ClrType.FullName} ({module}) maps to schema {schema}");
            }
        }

        return violations;
    }
}
