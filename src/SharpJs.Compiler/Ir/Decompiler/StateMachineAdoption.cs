using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

internal enum StateMachineKind
{
    Async,
    Iterator,
    AsyncIterator,
}

/// <summary>
/// Conservative admission result for native async/iterator recovery. A rejected
/// method keeps the compiler-generated state machine path unchanged.
/// </summary>
internal sealed record StateMachineAdmission(StateMachineKind Kind, bool Accepted, string Reason)
{
    public static StateMachineAdmission Reject(string reason) => new(StateMachineKind.Async, false, reason);
    public static StateMachineAdmission Admit(StateMachineKind kind) => new(kind, true, "supported compiler state machine");
}

/// <summary>
/// Only C# compiler-emitted async/iterator methods enter the native recovery
/// path. Hand-written IAsyncStateMachine implementations keep their original protocol.
/// </summary>
internal static class StateMachineAdoption
{
    internal const string AsyncAttribute = "System.Runtime.CompilerServices.AsyncStateMachineAttribute";
    internal const string IteratorAttribute = "System.Runtime.CompilerServices.IteratorStateMachineAttribute";
    internal const string AsyncIteratorAttribute = "System.Runtime.CompilerServices.AsyncIteratorStateMachineAttribute";
    internal const string ESNameAttribute = "SharpJs.Web.ESNameAttribute";

    internal static StateMachineAdmission Classify(MetadataReader metadata, MethodDefinitionHandle method)
    {
        if (metadata.GetMethodDefinition(method).RelativeVirtualAddress == 0)
            return StateMachineAdmission.Reject("method has no CIL body");

        string? asyncAttribute = null;
        string? iteratorAttribute = null;
        string? asyncIteratorAttribute = null;
        foreach (var handle in metadata.GetMethodDefinition(method).GetCustomAttributes())
        {
            var attribute = metadata.GetCustomAttribute(handle);
            var name = AttributeTypeName(metadata, attribute.Constructor);
            if (name == AsyncAttribute) asyncAttribute = name;
            else if (name == IteratorAttribute) iteratorAttribute = name;
            else if (name == AsyncIteratorAttribute) asyncIteratorAttribute = name;
        }

        if (asyncIteratorAttribute is not null)
            return asyncAttribute == null && iteratorAttribute == null
                ? StateMachineAdmission.Admit(StateMachineKind.AsyncIterator)
                : StateMachineAdmission.Reject("conflicting state machine attributes");
        if (asyncAttribute is not null && iteratorAttribute is not null)
            return StateMachineAdmission.Reject("method has both async and iterator state-machine attributes");
        if (asyncAttribute is not null)
            return StateMachineAdmission.Admit(StateMachineKind.Async);
        if (iteratorAttribute is not null)
            return StateMachineAdmission.Admit(StateMachineKind.Iterator);
        return StateMachineAdmission.Reject("not a C# compiler-generated async/iterator method");
    }

    internal static string? AttributeTypeName(MetadataReader metadata, EntityHandle constructor)
    {
        EntityHandle parent;
        switch (constructor.Kind)
        {
            case HandleKind.MemberReference:
                parent = metadata.GetMemberReference((MemberReferenceHandle)constructor).Parent;
                break;
            case HandleKind.MethodDefinition:
                parent = metadata.GetMethodDefinition((MethodDefinitionHandle)constructor).GetDeclaringType();
                break;
            default:
                return null;
        }

        switch (parent.Kind)
        {
            case HandleKind.TypeReference:
            {
                var type = metadata.GetTypeReference((TypeReferenceHandle)parent);
                var ns = metadata.GetString(type.Namespace);
                var name = metadata.GetString(type.Name);
                return ns.Length == 0 ? name : ns + "." + name;
            }
            case HandleKind.TypeDefinition:
            {
                var type = metadata.GetTypeDefinition((TypeDefinitionHandle)parent);
                var ns = metadata.GetString(type.Namespace);
                var name = metadata.GetString(type.Name);
                return ns.Length == 0 ? name : ns + "." + name;
            }
            case HandleKind.TypeSpecification:
                // Generic attribute constructors are not used by the state
                // machine attributes, but resolving through a type specification
                // would require decoding a signature. Reject conservatively.
                return null;
            default:
                return null;
        }
    }
}

/// <summary>
/// Metadata checks shared by native async and iterator translation.
/// </summary>
internal static class StateMachineNativeShape
{
    internal static IL.Call? TaskYieldCall(IL.ILInstruction value)
    {
        for (var depth = 0; depth < 8; depth++)
        {
            while (value is IL.AddressOf address) value = address.Value;
            if (value is IL.Conv conv)
            {
                value = conv.Argument;
                continue;
            }
            IL.ILVariable? variable = value switch
            {
                IL.LdLoca loadAddress => loadAddress.Variable,
                IL.LdLoc load => load.Variable,
                _ => null
            };
            if (variable is { StoreCount: 1 } &&
                variable.StoreInstructions.OfType<IL.StLoc>().SingleOrDefault() is { } store)
            {
                value = store.Value;
                continue;
            }
            break;
        }
        return value is IL.Call
        {
            Method: { Name: "Yield", DeclaringType.FullName: "System.Threading.Tasks.Task" },
            Arguments.Count: 0
        } call ? call : null;
    }

    internal static bool TryStaticFieldName(LoadedAssembly? assembly, MethodDefinitionHandle method,
        ICSharpCode.Decompiler.TypeSystem.IField field, out string name)
    {
        name = string.Empty;
        if (assembly is null || field.ParentModule?.MetadataFile?.Metadata.GetGuid(field.ParentModule.MetadataFile.Metadata.GetModuleDefinition().Mvid) !=
            assembly.Metadata.GetGuid(assembly.Metadata.GetModuleDefinition().Mvid) || field.MetadataToken.Kind != HandleKind.FieldDefinition) return false;
        var metadata = assembly.Metadata;
        var definition = metadata.GetFieldDefinition((FieldDefinitionHandle)field.MetadataToken);
        if (!definition.Attributes.HasFlag(FieldAttributes.Static)) return false;
        if (definition.Attributes.HasFlag(FieldAttributes.InitOnly) || definition.Attributes.HasFlag(FieldAttributes.Literal))
            return false;
        if (definition.GetDeclaringType() != metadata.GetMethodDefinition(method).GetDeclaringType()) return false;
        if (field.Type.FullName is not ("System.Int32" or "int32" or "int")) return false;
        foreach (var attributeHandle in definition.GetCustomAttributes())
        {
            var attribute = metadata.GetCustomAttribute(attributeHandle);
            if (StateMachineAdoption.AttributeTypeName(metadata, attribute.Constructor) == StateMachineAdoption.ESNameAttribute)
                return false;
        }
        name = JsNaming.EscapeModuleMember(metadata.GetString(definition.Name));
        return true;
    }

}
