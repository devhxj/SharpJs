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
    /// <remarks>静态接口槽由 MethodImpl 映射。即便实现来自基类，C# 也会在声明接口的层级生成转发方法。
    /// 不能按名称重新绑定，否则子类的同名静态方法会覆盖继承的映射或默认接口实现。</remarks>
    internal static Method? ResolveStatic(AssemblySet set, TypeNameFormatter formatter, TypeInfo constrained, Method declaration)
    {
        if (!IsStaticInterfaceMember(declaration)) return null;
        // MethodSpec 的 ELEMENT_TYPE_I4 等原语没有 TypeRef。只为签名原语查当前核心库定义，
        // 随后仍须按闭合 InterfaceImpl 和 MethodImpl 验证槽，不能按名称选择数值方法。
        if (!TypeFacts.TryResolve(set, constrained.Owner ?? set.Main, constrained, out var assembly, out var type) &&
            !(TypeShapeInfo.PrimitiveCode(constrained) != default &&
              FrameworkTypeInfo.TryFindCoreType(set, TypeFacts.RuntimeTypeTag(constrained), out assembly, out type))) return null;
        var constrainedOwner = new Owner(assembly, type, new(constrained.Args, declaration.Owner.Inst.MethodArgs));
        if (!Implements(set, formatter, constrainedOwner, declaration.Owner)) return null;
        foreach (var receiver in constrainedOwner.Hierarchy(set, formatter))
            if (ExplicitBody(set, formatter, receiver, declaration) is { } body)
                return body.Definition.Attributes.HasFlag(MethodAttributes.Static) &&
                    body.Definition.RelativeVirtualAddress != 0 ? body : null;
        return ResolveDefaultBody(set, formatter, constrainedOwner, declaration);
    }
}
