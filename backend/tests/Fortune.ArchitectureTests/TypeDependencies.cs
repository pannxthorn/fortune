using Mono.Cecil;
using Mono.Cecil.Cil;

namespace Fortune.ArchitectureTests;

/// <summary>
/// Reads the compiled IL of a type and lists every type it uses: base type, interfaces, attributes,
/// member signatures, local variables, and the types and members used inside method bodies.
/// </summary>
internal static class TypeDependencies
{
    public static IReadOnlySet<TypeReference> Of(TypeDefinition type)
    {
        var found = new HashSet<TypeReference>(TypeReferenceComparer.Instance);

        Add(found, type.BaseType);
        AddAttributes(found, type);
        foreach (var implemented in type.Interfaces)
        {
            Add(found, implemented.InterfaceType);
        }

        foreach (var field in type.Fields)
        {
            Add(found, field.FieldType);
            AddAttributes(found, field);
        }

        foreach (var property in type.Properties)
        {
            Add(found, property.PropertyType);
            AddAttributes(found, property);
        }

        foreach (var method in type.Methods)
        {
            AddMethod(found, method);
        }

        return found;
    }

    private static void AddMethod(HashSet<TypeReference> found, MethodDefinition method)
    {
        AddSignature(found, method);
        AddAttributes(found, method);
        if (!method.HasBody)
        {
            return;
        }

        foreach (var variable in method.Body.Variables)
        {
            Add(found, variable.VariableType);
        }

        foreach (var handler in method.Body.ExceptionHandlers)
        {
            Add(found, handler.CatchType);
        }

        foreach (var instruction in method.Body.Instructions)
        {
            AddOperand(found, instruction);
        }
    }

    private static void AddOperand(HashSet<TypeReference> found, Instruction instruction)
    {
        switch (instruction.Operand)
        {
            case TypeReference typeReference:
                Add(found, typeReference);
                break;
            case MethodReference methodReference:
                Add(found, methodReference.DeclaringType);
                AddSignature(found, methodReference);
                break;
            case FieldReference fieldReference:
                Add(found, fieldReference.DeclaringType);
                Add(found, fieldReference.FieldType);
                break;
        }
    }

    private static void AddSignature(HashSet<TypeReference> found, MethodReference method)
    {
        Add(found, method.ReturnType);
        foreach (var parameter in method.Parameters)
        {
            Add(found, parameter.ParameterType);
        }

        if (method is GenericInstanceMethod genericMethod)
        {
            foreach (var argument in genericMethod.GenericArguments)
            {
                Add(found, argument);
            }
        }
    }

    private static void AddAttributes(HashSet<TypeReference> found, ICustomAttributeProvider provider)
    {
        foreach (var attribute in provider.CustomAttributes)
        {
            Add(found, attribute.AttributeType);
        }
    }

    // Unwraps arrays, by-ref types and generics, so List<Member> counts as using Member.
    private static void Add(HashSet<TypeReference> found, TypeReference? type)
    {
        switch (type)
        {
            case null or GenericParameter:
                return;
            case GenericInstanceType generic:
                Add(found, generic.ElementType);
                foreach (var argument in generic.GenericArguments)
                {
                    Add(found, argument);
                }

                return;
            case TypeSpecification specification:
                Add(found, specification.ElementType);
                return;
            default:
                found.Add(type);
                return;
        }
    }

    private sealed class TypeReferenceComparer : IEqualityComparer<TypeReference>
    {
        public static TypeReferenceComparer Instance { get; } = new();

        public bool Equals(TypeReference? x, TypeReference? y) =>
            string.Equals(x?.FullName, y?.FullName, StringComparison.Ordinal);

        public int GetHashCode(TypeReference obj) => StringComparer.Ordinal.GetHashCode(obj.FullName);
    }
}
