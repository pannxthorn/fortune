namespace Fortune.ArchitectureTests.Samples.Divination;

public static class QueriesMembershipSchema
{
    public static string Sql() => """SELECT id FROM "membership"."members" """;
}
