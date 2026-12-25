using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>记录状态机特性的准入结果及回退原因。</summary>
/// <remarks>只有 Accepted 为真时 Kind 才有效。拒绝结果中的占位值不能用来推断方法协议。</remarks>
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
    private const string CompilerServices = "System.Runtime.CompilerServices.";
    internal const string AsyncAttribute = CompilerServices + nameof(AsyncStateMachineAttribute);
    internal const string IteratorAttribute = CompilerServices + nameof(IteratorStateMachineAttribute);
    internal const string AsyncIteratorAttribute = CompilerServices + nameof(AsyncIteratorStateMachineAttribute);
    internal const string ESNameAttribute = Bindings.ContractNames.ESNameAttribute;

    internal static StateMachineAdmission Classify(MetadataReader metadata, MethodDefinitionHandle method)
    {
        var definition = metadata.GetMethodDefinition(method);
        if (definition.RelativeVirtualAddress == 0)
            return StateMachineAdmission.Reject("method has no CIL body");

        // Scan all attributes before deciding. A conflicting pair must yield
        // the same rejection reason regardless of metadata order.
        bool hasAsync = false, hasIterator = false, hasAsyncIterator = false;
        foreach (var handle in definition.GetCustomAttributes())
        {
            var attribute = metadata.GetCustomAttribute(handle);
            switch (AttributeTypeName(metadata, attribute.Constructor))
            {
                case AsyncAttribute: hasAsync = true; break;
                case IteratorAttribute: hasIterator = true; break;
                case AsyncIteratorAttribute: hasAsyncIterator = true; break;
            }
        }

        if (hasAsyncIterator)
            return !hasAsync && !hasIterator
                ? StateMachineAdmission.Admit(StateMachineKind.AsyncIterator)
                : StateMachineAdmission.Reject("conflicting state machine attributes");
        if (hasAsync && hasIterator)
            return StateMachineAdmission.Reject("method has both async and iterator state-machine attributes");
        if (hasAsync)
            return StateMachineAdmission.Admit(StateMachineKind.Async);
        if (hasIterator)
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

        // The protocol uses non-generic attributes. A TypeSpec would require
        // signature decoding and cannot establish admission here.
        return parent.Kind switch
        {
            HandleKind.TypeReference => Naming.TypeReferenceFullName(metadata, (TypeReferenceHandle)parent),
            HandleKind.TypeDefinition => Naming.TypeDefinitionFullName(metadata, (TypeDefinitionHandle)parent),
            _ => null
        };
    }
}
