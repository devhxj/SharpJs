using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>可达性与栈验证共享 MemberRef 的开放声明。闭合签名相同的重载仍可能有不同的泛型约束。</summary>
internal static class FrameworkCall
{
    internal enum Factory { None, Expression, Dynamic }

    internal static string Declaration(MemberReference member, TypeNameFormatter formatter, TypeInfo owner,
        string name, string closed, bool methodSpec) => !methodSpec && owner.Args.IsEmpty ? closed :
        Naming.MethodSignatureText(member.DecodeMethodSignature(formatter, Instantiation.Empty), owner.DefinitionName + "::" + name);

    internal static Factory Classify(TypeInfo owner, string key)
    {
        var scope = owner.ReferenceAssemblyName;
        if (scope is "System.Linq.Expressions" or "System.Core")
        {
            if (WhiteList.ExpressionFactories.Contains(key)) return Factory.Expression;
            if (WhiteList.DynamicSites.Contains(key)) return Factory.Dynamic;
        }
        if (scope == "Microsoft.CSharp" && WhiteList.DynamicBinders.Contains(key)) return Factory.Dynamic;
        return FrameworkAssembly.IsCore(scope) && WhiteList.FieldFactories.Contains(key) ? Factory.Expression : Factory.None;
    }
}
