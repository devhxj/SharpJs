using System.Reflection;
using SharpJs.Compiler.Metadata;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Dispatching;

internal static partial class MethodDispatch
{
    internal static bool IsStaticInterfaceMember(Method declaration) =>
        declaration.Definition.Attributes.HasFlag(MethodAttributes.Static) &&
        TypeFacts.IsInterfaceDefinition(declaration.Owner.Assembly, declaration.Owner.Type);

    /// <summary>按 constrained. 指定的类型解析静态接口调用。每层显式 MethodImpl 优先，包括非公开实现。</summary>
    /// <remarks>保留互不继承的默认候选，直到所有类实现都已排除。多个同等具体的候选意味着无法唯一分派。</remarks>
    internal static Method? ResolveStatic(AssemblySet set, TypeNameFormatter formatter, TypeInfo constrained, Method declaration)
    {
        if (!IsStaticInterfaceMember(declaration) || constrained.Owner is not { } origin ||
            !TypeFacts.TryResolve(set, origin, constrained, out var assembly, out var type)) return null;
        var constrainedOwner = new Owner(assembly, type, new(constrained.Args, declaration.Owner.Inst.MethodArgs));
        var name = declaration.Name;
        var text = Naming.MethodSignatureText(declaration.Definition.DecodeSignature(formatter, declaration.Owner.Inst), name);
        List<Method> defaults = [];
        foreach (var receiver in constrainedOwner.Hierarchy(set, formatter))
        {
            if (ExplicitBody(set, formatter, receiver, declaration, name, text) is { } body &&
                body.Definition.Attributes.HasFlag(MethodAttributes.Static)) return body;
            if (receiver.Assembly.FindMethod(receiver.Type, name, text, receiver.Inst, formatter) is { } match)
            {
                var candidate = new Method(receiver, match);
                var attrs = candidate.Definition.Attributes;
                if ((attrs & (MethodAttributes.Static | MethodAttributes.MemberAccessMask)) ==
                    (MethodAttributes.Static | MethodAttributes.Public) && candidate.Definition.RelativeVirtualAddress != 0)
                    return candidate;
            }
            CollectDefaults(set, formatter, receiver, declaration, name, text, defaults);
        }
        return SelectDefault(declaration, defaults);
    }
}
