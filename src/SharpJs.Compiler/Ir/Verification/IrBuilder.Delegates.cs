using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    /// <summary>在独立的形参栈上验证取址目标。外层栈仅消耗 ldvirtftn 的接收者并得到一个方法指针。</summary>
    /// <remarks>捕获目标是对象。值类型实例调用取得同一个箱的托管地址，写入对后续调用可见。</remarks>
    private static bool LowerLoadFunction(ref LowerContext ctx, IlInstruction insn, RawCall? raw,
        ResolvedMethod? resolved, WhiteListLookup.Result lookup, bool isVirtual)
    {
        var signature = raw?.Signature ?? resolved!.Value.Signature;
        var owner = raw?.Parent ?? resolved!.Value.OwnerType(closed: true);
        bool instance = signature.Header.IsInstance;
        if (isVirtual && !instance || (raw?.Name ?? resolved?.Name) is ".ctor" or ".cctor")
            return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 无法对 {lookup.Signature} 使用 {insn.OpCode.Mnemonic}。");

        var call = ctx;
        call.Stack = new(ArgumentCount(signature));
        call.Ops = ImmutableArray.CreateBuilder<IrOp>();
        call.NextInstruction = null;
        call.IsConstructor = false;
        int? virtualSlot = null;
        if (instance)
        {
            TypeInfo? receiver = null;
            if (isVirtual)
            {
                if (!ctx.TryPop(insn, out var slot, out var state)) return false;
                virtualSlot = slot;
                receiver = state.ExactType;
            }
            call.Push(StackType.Object, exactType: receiver ?? owner);
        }
        foreach (var parameter in signature.ParameterTypes)
            call.Push(StorageStack(ctx.Set, ctx.Formatter, parameter), exactType: parameter);
        var parameters = call.Stack.Select(s => s.Type).ToImmutableArray();

        if (instance && TypeFacts.IsValueType(ctx.Set, owner, ctx.Formatter))
        {
            call.Ops.Add(new IrUnboxAny(0, StackType.ManagedRef, 0, TypeFacts.RuntimeTypeTag(owner), true));
            call.Stack[0] = new(StackType.ManagedRef, ExactType: owner);
        }

        int prefix = call.Ops.Count;
        if (!LowerResolvedInvocation(ref call, insn, raw, resolved, lookup, isVirtual, out var implementation)) return false;
        // 表达式树和动态站点等协议只验证栈效果，由外围 IL 恢复。没有独立调用体时必须在此拒绝，
        // 否则会把拆箱当成返回值，或直到发射时才发现委托缺少实际操作。
        if (call.Ops.Count == prefix || call.Stack.Count != (signature.ReturnType == TypeInfo.Void ? 0 : 1))
            return ctx.Error(DiagnosticIds.UnmappedApi,
                $"{ctx.Display} 在 IL_{insn.Offset:X4} 无法为 {lookup.Signature} 生成独立的间接调用。");

        // 同一个 MemberRef 在不同调用程序集中的令牌不同，共享导出又可能代表多个重载。
        // 优先使用定义身份，缺少映像时使用原声明范围、签名和闭合实参。
        string key;
        if ((implementation ?? resolved?.Declaration ?? lookup.InheritedDeclaration) is { } definition)
            key = $"{ctx.Set.IndexOf(definition.Owner.Assembly)}:{MetadataTokens.GetToken(definition.Handle)}:{definition.Owner.Inst.Key}";
        else if (raw is { } reference)
            key = $"{WhiteListLookup.AssemblyName(ctx.Set, owner)}:{reference.FullSignature}:{new Instantiation(owner.Args, reference.MethodArgs).Key}";
        else return false;

        ctx.Ops.Add(new IrLoadFunction(ctx.Push(StackType.NativeInt), instance, key, virtualSlot,
            new(parameters, call.Ops.ToImmutable())));
        return true;
    }

    private static bool? TryLowerDelegateRuntimeCall(ref LowerContext ctx, IlInstruction insn, TypeInfo declaringType,
        string methodName, MethodSignature<TypeInfo> sig)
    {
        if (!sig.Header.IsInstance || methodName != "Invoke" ||
            !TypeFacts.IsDelegateType(ctx.Set, ctx.OwnerAssembly, declaringType, ctx.Formatter)) return null;
        if (!TryPopArgs(ref ctx, insn, sig.ParameterTypes.Length, out var args) ||
            !ctx.TryPop(insn, out var delSlot, out _)) return false;
        if (sig.ReturnType.Display == "void")
        {
            ctx.Ops.Add(new IrInvokeDelegate(null, null, delSlot, [.. args]));
            return true;
        }
        var clone = TypeFacts.IsStructType(ctx.Set, sig.ReturnType, ctx.Formatter);
        var stack = clone ? StackType.ValueType : StorageStack(ctx.Set, ctx.Formatter, sig.ReturnType);
        var slot = ctx.Push(stack, sig.ReturnType.Display == "float32", clone, exactType: sig.ReturnType);
        ctx.Ops.Add(new IrInvokeDelegate(slot, stack, delSlot, [.. args], CloneReturn: clone));
        return true;
    }
}
