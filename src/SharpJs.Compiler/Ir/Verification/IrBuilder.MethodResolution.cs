using System.Reflection.Metadata;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    /// <summary>定义所在程序集和闭合实例决定分派槽，不能仅凭原始引用的类型名选择实现。</summary>
    private readonly record struct ResolvedMethod(
        LoadedAssembly Assembly, MethodDefinitionHandle Handle, string Name, MethodSignature<TypeInfo> Signature,
        TypeDefinitionHandle DeclaringType, Instantiation Inst, string FullSignature)
    {
        public MethodDispatch.Method Declaration => new(new(Assembly, DeclaringType, Inst), Handle);

        // 委托与构造器绑定需要闭合名称。普通宿主和内部类型沿用定义名，类型实参单独传递。
        public TypeInfo OwnerType(bool closed = false)
        {
            var name = Assembly.TypeName(DeclaringType);
            return new TypeInfo(closed ? Naming.TypeWithArgs(name, Inst.TypeArgs) : name,
                TypeSource.Definition, DeclaringType, Assembly, Inst.TypeArgs);
        }
    }

    private static ResolvedMethod? ResolveMethod(ref LowerContext ctx, RawCall call)
    {
        if (!TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, call.Parent, out var target, out var declaringType))
            return null;
        if (call.Resolve(target, declaringType, ctx.Formatter) is not { } match)
            return null;
        return new ResolvedMethod(target, match, call.Name, call.Signature, declaringType, call.Context,
            call.SignatureOn(target, declaringType, call.Context));
    }
}
