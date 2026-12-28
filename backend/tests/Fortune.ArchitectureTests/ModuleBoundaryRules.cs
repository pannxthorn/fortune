using System.Text.RegularExpressions;
using Fortune.Infrastructure.Persistence;
using Mono.Cecil;
using Mono.Cecil.Cil;

namespace Fortune.ArchitectureTests;

/// <summary>
/// docs/02-architecture.md: code in one module must not use another module's entities or schema.
/// Another module's contracts (types in a "Contracts" namespace) are allowed.
/// </summary>
internal static class ModuleBoundaryRules
{
    private const string OwnNamespacePrefix = "Fortune.";
    private const string ContractsSegment = "Contracts";

    public static IReadOnlyList<string> FindViolations(IEnumerable<TypeDefinition> types)
    {
        var violations = new List<string>();
        foreach (var type in types.SelectMany(WithNestedTypes))
        {
            var module = ModuleSchemas.ForNamespace(NamespaceOf(type));
            if (module is null)
            {
                continue;
            }

            violations.AddRange(FindForeignTypes(type, module));
            violations.AddRange(FindForeignSchemas(type, module));
        }

        return violations;
    }

    private static IEnumerable<string> FindForeignTypes(TypeDefinition type, string module)
    {
        foreach (var dependency in TypeDependencies.Of(type))
        {
            var dependencyNamespace = NamespaceOf(dependency);
            if (!dependencyNamespace.StartsWith(OwnNamespacePrefix, StringComparison.Ordinal)
                || dependencyNamespace.Split('.').Contains(ContractsSegment, StringComparer.Ordinal))
            {
                continue;
            }

            var dependencyModule = ModuleSchemas.ForNamespace(dependencyNamespace);
            if (dependencyModule is not null && !string.Equals(dependencyModule, module, StringComparison.Ordinal))
            {
                yield return $"{type.FullName} ({module}) uses {dependency.FullName} ({dependencyModule})";
            }
        }
    }

    private static IEnumerable<string> FindForeignSchemas(TypeDefinition type, string module)
    {
        var literals = type.Methods
            .Where(method => method.HasBody)
            .SelectMany(method => method.Body.Instructions)
            .Where(instruction => instruction.OpCode == OpCodes.Ldstr)
            .Select(instruction => (string)instruction.Operand);

        foreach (var literal in literals)
        {
            foreach (var schema in ModuleSchemas.All.Where(schema => !string.Equals(schema, module, StringComparison.Ordinal)))
            {
                if (SchemaQualifiedName(schema).IsMatch(literal))
                {
                    yield return $"{type.FullName} ({module}) queries schema {schema}: \"{literal}\"";
                }
            }
        }
    }

    // Matches SQL such as: membership.members, "membership"."members", MEMBERSHIP . members
    private static Regex SchemaQualifiedName(string schema) => new(
        $"""(?<![\w.])"?{schema}"?\s*\.\s*"?[a-z_]""",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    private static IEnumerable<TypeDefinition> WithNestedTypes(TypeDefinition type) =>
        type.NestedTypes.SelectMany(WithNestedTypes).Prepend(type);

    // Nested types (including compiler-generated lambdas and async state machines) have no
    // namespace of their own, so use the namespace of the outermost declaring type.
    private static string NamespaceOf(TypeReference type)
    {
        while (type.DeclaringType is not null)
        {
            type = type.DeclaringType;
        }

        return type.Namespace;
    }
}
