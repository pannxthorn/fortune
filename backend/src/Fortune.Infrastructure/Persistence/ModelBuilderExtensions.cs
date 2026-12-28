using Microsoft.EntityFrameworkCore;

namespace Fortune.Infrastructure.Persistence;

public static class ModelBuilderExtensions
{
    /// <summary>
    /// Puts every entity that has no schema yet into the schema of the module it belongs to.
    /// Call this after the entity configurations have been applied.
    /// </summary>
    public static ModelBuilder ApplyModuleSchemas(this ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (entityType.IsOwned() || entityType.GetSchema() is not null)
            {
                continue;
            }

            var schema = ModuleSchemas.ForType(entityType.ClrType);
            if (schema is not null)
            {
                entityType.SetSchema(schema);
            }
        }

        return modelBuilder;
    }
}
