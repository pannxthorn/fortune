using Fortune.ArchitectureTests.Samples.Membership;

namespace Fortune.ArchitectureTests.Samples.Divination;

public static class UsesMembershipEntityInsideMethod
{
    public static Guid NewMemberId()
    {
        var member = new SampleMember { Id = Guid.CreateVersion7() };
        return member.Id;
    }
}
