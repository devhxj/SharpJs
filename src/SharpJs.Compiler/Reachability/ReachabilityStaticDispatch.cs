using System.Reflection.Metadata;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Reachability;

/// <summary>Closure helpers for C# 11 static abstract/virtual interface dispatch.</summary>
internal static class ReachabilityStaticDispatch
{
    internal readonly record struct Resolution(
        MethodDispatch.Method Implementation,
        bool IsInterfaceDefaultBody,
        string? InterfaceJsName);

    internal static Resolution? Resolve(AssemblySet set, TypeNameFormatter formatter,
        MethodDispatch.Method declaration, TypeInfo constrained)
    {
        if (!MethodDispatch.IsStaticInterfaceMember(declaration) ||
            MethodDispatch.IsFrameworkGenericMathOperator(declaration))
            return null;
        if (MethodDispatch.ResolveStatic(set, formatter, constrained, declaration) is not { } implementation)
            return null;
        var owner = implementation.Owner;
        var isInterface = TypePlan.IsInterfaceDefinition(owner.Assembly, owner.Type);
        var isDefault = isInterface &&
                        owner.Assembly == declaration.Owner.Assembly &&
                        owner.Type == declaration.Owner.Type;
        var jsName = isInterface
            ? TypePlan.InternalTypeJsName(owner.Assembly, owner.Type, owner.Inst.TypeArgs)
            : null;
        return new Resolution(implementation, isDefault, jsName);
    }
}
