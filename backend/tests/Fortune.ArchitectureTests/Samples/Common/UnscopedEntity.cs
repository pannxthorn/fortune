namespace Fortune.ArchitectureTests.Samples.Common;

/// <summary>An entity outside every module, so it gets no module schema.</summary>
public sealed class UnscopedEntity
{
    public Guid Id { get; init; }
}
