using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    /// <summary>调用点的闭合 MemberRef。即使找不到 MethodDef，也能用原签名查表和报告诊断。</summary>
    /// <remarks>保留 MethodSpec 身份，区分泛型方法与普通构造器。数组伪方法另需调用方的泛型上下文。</remarks>
    private readonly record struct RawCall(
        TypeInfo Parent,
        string Name,
        MethodSignature<TypeInfo> Signature,
        ImmutableArray<TypeInfo> MethodArgs,
        string FullSignature,
        MemberReference Member,
        bool IsSpecification)
    {
        public bool IsFramework => FrameworkAssembly.IsFramework(Parent.ReferenceAssemblyName);

        /// <summary>用 MemberRef 原始形参匹配运行时声明。闭合后两个不同重载可能具有相同的实参类型。</summary>
        public string DeclarationSignature(TypeNameFormatter formatter) =>
            FrameworkCall.Declaration(Member, formatter, Parent, Name, FullSignature, IsSpecification);
    }

    /// <summary>定义所在程序集和闭合实例决定分派槽，不能仅凭原始引用的类型名选择实现。</summary>
    private readonly record struct ResolvedMethod(
        LoadedAssembly Assembly, MethodDefinitionHandle Handle, string Name, MethodSignature<TypeInfo> Signature,
        TypeDefinitionHandle DeclaringType, Instantiation Inst, string FullSignature)
    {
        // 委托与构造器绑定需要闭合名称。普通宿主和内部类型沿用定义名，类型实参单独传递。
        public TypeInfo OwnerType(bool closed = false)
        {
            var name = Assembly.TypeName(DeclaringType);
            return new TypeInfo(closed ? Naming.TypeWithArgs(name, Inst.TypeArgs) : name,
                TypeSource.Definition, DeclaringType, Assembly, Inst.TypeArgs);
        }
    }

    private static EntityHandle ReadMethodHandle(ref LowerContext ctx, IlInstruction insn,
        out ImmutableArray<TypeInfo> methodArgs)
    {
        var handle = MetadataTokens.EntityHandle(insn.Operand.Token);
        methodArgs = default;
        if (handle.Kind == HandleKind.MethodSpecification)
        {
            var spec = ctx.OwnerAssembly.Metadata.GetMethodSpecification((MethodSpecificationHandle)handle);
            methodArgs = spec.DecodeSignature(ctx.Formatter, ctx.Inst);
            handle = spec.Method;
        }
        return handle;
    }

    private static RawCall ReadRawCall(ref LowerContext ctx, EntityHandle handle, ImmutableArray<TypeInfo> arguments)
    {
        var metadata = ctx.OwnerAssembly.Metadata;
        var methodArgs = arguments.IsDefault ? ImmutableArray<TypeInfo>.Empty : arguments;
        var member = metadata.GetMemberReference((MemberReferenceHandle)handle);
        var parent = TokenResolver.TypeOf(ctx.OwnerAssembly, member.Parent, ctx.Formatter, ctx.Inst);
        var name = metadata.GetString(member.Name);
        var signature = member.DecodeMethodSignature(ctx.Formatter, new Instantiation(parent.Args, methodArgs));
        var full = Naming.MethodSignatureText(signature, parent.Display + "::" + name);
        return new RawCall(parent, name, signature, methodArgs, full, member, !arguments.IsDefault);
    }

    private static ResolvedMethod? ResolveMethod(ref LowerContext ctx, IlInstruction insn, EntityHandle handle,
        ImmutableArray<TypeInfo> methodArgs, RawCall? raw = null)
    {
        if (handle.Kind == HandleKind.MethodDefinition)
        {
            var assembly = ctx.OwnerAssembly;
            var definition = (MethodDefinitionHandle)handle;
            var def = assembly.Metadata.GetMethodDefinition(definition);
            var name = assembly.Metadata.GetString(def.Name);
            var owner = def.GetDeclaringType();
            var typeCount = assembly.Metadata.GetTypeDefinition(owner).GetGenericParameters().Count;
            var enclosingArgs = typeCount > 0 && !ctx.Inst.TypeArgs.IsDefaultOrEmpty && ctx.Inst.TypeArgs.Length >= typeCount
                ? (ctx.Inst.TypeArgs.Length == typeCount ? ctx.Inst.TypeArgs : [.. ctx.Inst.TypeArgs.Take(typeCount)])
                : ImmutableArray<TypeInfo>.Empty;
            var inst = new Instantiation(enclosingArgs, methodArgs.IsDefault ? [] : methodArgs);
            var signature = def.DecodeSignature(ctx.Formatter, inst);
            var full = Naming.MethodSignatureText(signature, Naming.TypeWithArgs(assembly.TypeName(owner), enclosingArgs) + "::" + name);
            return new ResolvedMethod(assembly, definition, name, signature, owner, inst, full);
        }
        if (handle.Kind != HandleKind.MemberReference)
        {
            ctx.Error(DiagnosticIds.UnsupportedIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 使用了不支持的调用 token 0x{MetadataTokens.GetToken(handle):X8}。");
            return null;
        }

        var call = raw ?? ReadRawCall(ref ctx, handle, methodArgs);
        if (!TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, call.Parent, out var target, out var declaringType))
            return null;
        var targetInst = new Instantiation(call.Parent.Args, call.MethodArgs);
        var signatureName = Naming.MethodSignatureText(call.Signature, call.Name);
        if (target.FindMethod(declaringType, call.Name, signatureName, targetInst, ctx.Formatter) is not { } match)
            return null;
        var qualifier = Naming.TypeWithArgs(target.TypeName(declaringType), call.Parent.Args);
        var resolved = Naming.MethodSignatureText(call.Signature, qualifier + "::" + call.Name);
        return new ResolvedMethod(target, match, call.Name, call.Signature, declaringType, targetInst, resolved);
    }

    private static EntityHandle? EntityHandleOrNull(this MetadataReader _, int token)
        => (token & 0xFF000000) == 0x70000000 ? null : MetadataTokens.EntityHandle(token);
}
