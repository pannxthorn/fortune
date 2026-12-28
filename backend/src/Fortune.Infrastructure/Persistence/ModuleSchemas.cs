namespace Fortune.Infrastructure.Persistence;

/// <summary>
/// Each module keeps its tables in a PostgreSQL schema named after the module.
/// A type belongs to a module when one of its namespace segments is the module name,
/// for example Fortune.Domain.Billing.Subscription belongs to "billing".
/// </summary>
public static class ModuleSchemas
{
    public const string Divination = "divination";
    public const string Membership = "membership";
    public const string Billing = "billing";
    public const string Notifications = "notifications";

    public static IReadOnlyList<string> All { get; } = [Divination, Membership, Billing, Notifications];

    public static string? ForType(Type type)
    {
        ArgumentNullException.ThrowIfNull(type);

        return ForNamespace(type.Namespace);
    }

    public static string? ForNamespace(string? typeNamespace)
    {
        if (typeNamespace is null)
        {
            return null;
        }

        foreach (var segment in typeNamespace.Split('.'))
        {
            var schema = All.FirstOrDefault(name => string.Equals(name, segment, StringComparison.OrdinalIgnoreCase));
            if (schema is not null)
            {
                return schema;
            }
        }

        return null;
    }
}
