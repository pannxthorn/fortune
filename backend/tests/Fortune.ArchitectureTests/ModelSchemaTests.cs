using Fortune.ArchitectureTests.Samples.Common;
using Fortune.ArchitectureTests.Samples.Divination;
using Fortune.ArchitectureTests.Samples.Membership;
using Fortune.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.Conventions;

namespace Fortune.ArchitectureTests;

public sealed class ModelSchemaTests
{
    [Fact]
    public void AppDbContext_MapsEveryEntityToItsModuleSchema()
    {
        // Building the model does not open a connection, so no database is needed here.
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost")
            .UseSnakeCaseNamingConvention()
            .Options;
        using var context = new AppDbContext(options);

        var violations = ModelSchemaRules.FindViolations(context.GetService<IDesignTimeModel>().Model);

        violations.ShouldBeEmpty();
    }

    [Fact]
    public void ApplyModuleSchemas_EntityWithoutSchema_GoesToItsModuleSchema()
    {
        var model = BuildModel(builder =>
        {
            builder.Entity<SampleReading>();
            builder.Entity<SampleMember>();
        });

        model.FindEntityType(typeof(SampleReading))!.GetSchema().ShouldBe(ModuleSchemas.Divination);
        model.FindEntityType(typeof(SampleMember))!.GetSchema().ShouldBe(ModuleSchemas.Membership);
        ModelSchemaRules.FindViolations(model).ShouldBeEmpty();
    }

    [Fact]
    public void FindViolations_EntityMappedToOtherModuleSchema_IsReported()
    {
        var model = BuildModel(builder => builder.Entity<MisplacedEntity>().ToTable("misplaced", ModuleSchemas.Membership));

        var violations = ModelSchemaRules.FindViolations(model);

        violations.ShouldHaveSingleItem().ShouldContain("(divination) maps to schema membership");
    }

    [Fact]
    public void FindViolations_EntityOutsideEveryModule_IsReported()
    {
        var model = BuildModel(builder => builder.Entity<UnscopedEntity>());

        var violations = ModelSchemaRules.FindViolations(model);

        violations.ShouldHaveSingleItem().ShouldContain("is not in a module schema");
    }

    private static IModel BuildModel(Action<ModelBuilder> configure)
    {
        var builder = NpgsqlConventionSetBuilder.CreateModelBuilder();
        configure(builder);
        builder.ApplyModuleSchemas();

        return builder.FinalizeModel();
    }
}
