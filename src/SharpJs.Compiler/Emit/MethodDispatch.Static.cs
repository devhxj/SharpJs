using System.Reflection;
using SharpJs.Compiler.Metadata;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Emit;

internal static partial class MethodDispatch
{
    internal static bool IsStaticInterfaceMember(Method declaration) =>
        declaration.Definition.Attributes.HasFlag(MethodAttributes.Static) &&
        TypePlan.IsInterfaceDefinition(declaration.Owner.Assembly, declaration.Owner.Type);

    internal static bool IsFrameworkGenericMathOperator(Method declaration) =>
        TypePlan.IsFrameworkAssembly(declaration.Owner.Assembly.Name) &&
        declaration.Owner.Assembly.TypeName(declaration.Owner.Type).StartsWith("System.Numerics.I", StringComparison.Ordinal);

    // Static dispatch is resolved at the constrained call site. Explicit
    // MethodImpl mappings take precedence, including non-public implementations.
    internal static Method? ResolveStatic(AssemblySet set, TypeNameFormatter formatter, TypeInfo constrained, Method declaration)
    {
        if (!IsStaticInterfaceMember(declaration) || constrained.Owner is not { } origin ||
            !TypePlan.TryResolve(set, origin, constrained, out var assembly, out var type)) return null;
        var receiver = new Owner(assembly, type, new(constrained.Args, declaration.Owner.Inst.MethodArgs));
        var name = declaration.Name;
        var text = Naming.MethodSignatureText(declaration.Definition.DecodeSignature(formatter, declaration.Owner.Inst), name);
        List<Method> defaults = [];
        for (int depth = 0; depth < 64; depth++)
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
            foreach (var entry in receiver.Definition.GetInterfaceImplementations())
            {
                var handle = receiver.Assembly.Metadata.GetInterfaceImplementation(entry).Interface;
                var info = TokenResolver.TypeOf(receiver.Assembly, handle, formatter, receiver.Inst);
                if (!TypePlan.TryResolve(set, receiver.Assembly, info, out var asm, out var iface)) continue;
                var owner = new Owner(asm, iface, new(info.Args, declaration.Owner.Inst.MethodArgs));
                if (ExplicitBody(set, formatter, owner, declaration, name, text) is not { } inherited ||
                    defaults.Any(m => m.Owner.ClassName == owner.ClassName || Declares(set, formatter, m.Owner, owner))) continue;
                defaults.RemoveAll(m => Declares(set, formatter, owner, m.Owner));
                defaults.Add(inherited);
            }
            if (receiver.Parent(set, formatter) is not { } next) break;
            receiver = next;
        }
        if (defaults.Count > 1) return null;
        var selected = defaults.Count == 1 ? defaults[0] : declaration;
        return selected.Definition.RelativeVirtualAddress == 0 ? null : selected;
    }
}
