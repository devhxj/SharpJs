using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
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
            return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 无法对 {lookup.Signature} 使用 {insn.Mnemonic}。");

        var call = ctx;
        call.Stack = new(ArgumentCount(signature));
        call.Ops = ImmutableArray.CreateBuilder<IrOp>();
        call.IsConstructor = false;
        int? virtualSlot = null;
        if (instance)
        {
            TypeInfo? receiver = null;
            if (isVirtual)
            {
                var slot = ctx.Pop(out var state);
                virtualSlot = slot;
                receiver = state.ExactType;
            }
            call.Push(StackType.Object, exactType: receiver ?? owner);
        }
        foreach (var parameter in signature.ParameterTypes)
            call.Push(StorageStack(ctx.Formatter, parameter), exactType: parameter);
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
            key = Naming.MethodIdentity(definition.Owner.Assembly, definition.Definition, ctx.Formatter) + "|" + definition.Owner.Inst.Key;
        else if (raw is { } reference)
            key = $"{owner.SignatureIdentity}::{reference.Name}|{Naming.SignatureKey(reference.Signature)}|{Instantiation.ArgumentsKey(reference.MethodArgs)}";
        else return false;

        ctx.Ops.Add(new IrLoadFunction(ctx.Push(StackType.NativeInt), instance, key, virtualSlot,
            new(parameters, call.Ops.ToImmutable())) { PointerSignature = StaticPointerSignature.FromMethod(signature) });
        return true;
    }

    private static bool? TryLowerDelegateRuntimeCall(ref LowerContext ctx, TypeInfo declaringType,
        string methodName, MethodSignature<TypeInfo> sig)
    {
        if (!sig.Header.IsInstance || methodName != "Invoke" ||
            !TypeFacts.IsDelegateType(ctx.Set, ctx.OwnerAssembly, declaringType, ctx.Formatter)) return null;
        var args = ctx.PopArguments(sig.ParameterTypes.Length);
        var delSlot = ctx.Pop();
        if (sig.ReturnType == TypeInfo.Void)
        {
            ctx.Ops.Add(new IrInvokeDelegate(null, null, delSlot, [.. args])
                { Boundary = DelegateBoundary(sig, ctx.Boundaries) });
            return true;
        }
        var clone = TypeFacts.NeedsValueCopy(ctx.Set, sig.ReturnType, ctx.Formatter);
        var stack = clone ? StackType.ValueType : StorageStack(ctx.Formatter, sig.ReturnType);
        var slot = ctx.Push(stack, isStruct: clone, exactType: sig.ReturnType);
        var boundary = DelegateBoundary(sig, ctx.Boundaries);
        ctx.Ops.Add(new IrInvokeDelegate(slot, stack, delSlot, [.. args], CloneReturn: clone && boundary?.Result.StructLayout == null)
            { Boundary = boundary });
        return true;
    }

    /// <summary>自举方法内部调用已擦除的回调时，使用与直接 Invoke 相同的闭合参数和结果转换。</summary>
    /// <remarks>只转换声明本身要求的委托。List&lt;Func&lt;T&gt;&gt;.Add(T) 的形参是数据，
    /// 即使闭合后也为委托，替换它会破坏取回的引用身份。按需解码开放签名以区分这两种情况。</remarks>
    private static ImmutableArray<CallbackArgument> ImportedCallbacks(ref LowerContext ctx,
        ImmutableArray<TypeInfo> parameters, bool hasReceiver, MethodDefinition? declaration, RawCall? reference,
        ImmutableArray<TypeInfo> implementation)
    {
        ImmutableArray<TypeInfo> open = default;
        ImmutableArray<CallbackArgument>.Builder? result = null;
        for (int i = 0; i < parameters.Length; i++)
        {
            if (!parameters[i].IsNamed ||
                TypeFacts.DelegateSignature(ctx.Set, ctx.OwnerAssembly, parameters[i], ctx.Formatter) is not { } invoke)
                continue;
            if (open.IsDefault)
                open = reference?.Declaration(ctx.Formatter).ParameterTypes ??
                    declaration?.DecodeSignature(ctx.Formatter, Instantiation.Empty).ParameterTypes ?? parameters;
            if (open[i].IsGenericParameter) continue;
            int index = hasReceiver ? i + 1 : i;
            var signature = DelegateBoundary(invoke, ctx.Boundaries);
            bool invocationOnly = index < implementation.Length && implementation[index] is
                { Source: TypeSource.Definition } marker && marker.DefinitionName == typeof(IInvocationCallback).FullName;
            if (invocationOnly || signature != null)
                (result ??= ImmutableArray.CreateBuilder<CallbackArgument>()).Add(new(index, signature, invocationOnly));
        }
        return result?.ToImmutable() ?? [];
    }

    /// <summary>只为表示确实变化的委托记录转换。简单签名保留原生可选调用和直接转发。</summary>
    private static WebSignature? DelegateBoundary(MethodSignature<TypeInfo> signature, BoundaryContext boundaries, bool creation = false)
    {
        var projection = creation ? boundaries.Callback(signature) : boundaries.Call(signature);
        // bool 的转换只在出站方向需要。构造时转换回调结果，调用时转换传入 JS 的实参。
        return projection.Result.NeedsInbound || creation && projection.Result.Kind == ValueKind.Boolean ||
            projection.Parameters.Any(p => p.NeedsInbound || !creation && p.Kind == ValueKind.Boolean)
            ? projection : null;
    }
}
