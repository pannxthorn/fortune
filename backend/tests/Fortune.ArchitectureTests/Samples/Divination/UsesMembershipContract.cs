using Fortune.ArchitectureTests.Samples.Membership.Contracts;

namespace Fortune.ArchitectureTests.Samples.Divination;

public sealed class UsesMembershipContract(IMemberDirectory members)
{
    public Task<IReadOnlyList<Guid>> GetDueMembersAsync(CancellationToken cancellationToken) =>
        members.GetDueMemberIdsAsync(cancellationToken);
}
