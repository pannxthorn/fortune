namespace Fortune.ArchitectureTests.Samples.Membership.Contracts;

public interface IMemberDirectory
{
    Task<IReadOnlyList<Guid>> GetDueMemberIdsAsync(CancellationToken cancellationToken);
}
