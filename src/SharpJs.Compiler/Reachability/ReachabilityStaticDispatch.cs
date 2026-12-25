using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Metadata;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Reachability;

/// <summary>将静态接口分派结果转换为闭包所需的实现和接口类型依赖。</summary>
internal static class ReachabilityStaticDispatch
{
    /// <summary>InterfaceJsName 标识需要发射的接口，包括在派生接口上提供的实现。IsInterfaceDefaultBody 只标记原声明接口。</summary>
    internal readonly record struct Resolution(
        MethodDispatch.Method Implementation,
        bool IsInterfaceDefaultBody,
        string? InterfaceJsName);

    internal static Resolution? Resolve(AssemblySet set, TypeNameFormatter formatter,
        MethodDispatch.Method declaration, TypeInfo constrained)
    {
        if (MethodDispatch.ResolveStatic(set, formatter, constrained, declaration) is not { } implementation)
            return null;
        var owner = implementation.Owner;
        var isInterface = TypeFacts.IsInterfaceDefinition(owner.Assembly, owner.Type);
        var isDefault = isInterface &&
                        owner.Assembly == declaration.Owner.Assembly &&
                        owner.Type == declaration.Owner.Type;
        var jsName = isInterface ? owner.ClassName : null;
        return new Resolution(implementation, isDefault, jsName);
    }
}
