using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    // 只读值的工厂不提供可变存储。读和取址共享值表示，写操作必须走普通字段解析。
    private static bool? BclField(ref LowerContext ctx, IlInstruction insn)
    {
        if (insn.OpCode.Mnemonic is not ("ldsfld" or "ldsflda")) return null;
        var metadata = ctx.OwnerAssembly.Metadata;
        if (metadata.EntityHandleOrNull(insn.Operand.Token) is not { Kind: HandleKind.MemberReference } handle) return null;
        var member = metadata.GetMemberReference((MemberReferenceHandle)handle);
        var owner = TokenResolver.TypeOf(ctx.OwnerAssembly, member.Parent, ctx.Formatter, ctx.Inst);
        if (!FrameworkAssembly.IsFramework(owner.ReferenceAssemblyName)) return null;
        var type = member.DecodeFieldSignature(ctx.Formatter, new Instantiation(owner.Args, ctx.Inst.MethodArgs));
        var key = FieldBindings.MemberSignature(type, owner.Display, metadata.GetString(member.Name));
        if (!WhiteList.Runtime.CilFields.TryGetValue(key, out var read)) return null;
        var result = insn.OpCode.Mnemonic == "ldsflda" ? StackType.ManagedRef : StackType.ValueType;
        ctx.Ops.Add(new IrRuntimeCall(ctx.Push(result, exactType: type), result, read, []));
        return true;
    }

    /// <summary>受约束的 Object.ToString 以闭合值类型重新查询，保留显式拒绝和用户覆盖。</summary>
    private static bool? ConstrainedString(ref LowerContext ctx, IlInstruction insn, RawCall call)
    {
        if (ctx.ConstrainedType is not { } receiver || call.Name != nameof(object.ToString) ||
            TypeShapeInfo.PrimitiveCode(call.Parent) != PrimitiveTypeCode.Object ||
            call.Signature is not { Header.IsInstance: true, ParameterTypes: [], ReturnType.Display: "string" })
            return null;
        bool primitive = TypeFacts.IsPrimitiveValueType(receiver);
        if (!primitive && !FrameworkAssembly.IsFramework(receiver.DeclaredAssemblyName)) return null;
        var key = Naming.MethodSignatureText(call.Signature, receiver.Display + "::" + call.Name);
        if (ctx.Bindings.TryGet(key, out var binding))
            return LowerBindingCall(ref ctx, insn, binding, key, call.Signature.ParameterTypes,
                call.Signature.ReturnType, hasReceiver: true);
        if (primitive)
        {
            if (!ctx.TryPop(insn, out var value, out _)) return false;
            AddRuntime(ref ctx, RuntimeOp.PrimitiveString, [value, LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(receiver))],
                StackType.Object, call.Signature.ReturnType);
            return true;
        }
        return WhiteList.Runtime.CilCalls.TryGetValue(key, out var mapped) && !mapped.RawStack
            ? LowerIntrinsic(ref ctx, insn, call, mapped.Operation, false, mapped) : null;
    }
}
