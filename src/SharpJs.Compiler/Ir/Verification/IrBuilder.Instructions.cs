using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static bool TryLowerInstruction(ref LowerContext ctx, IlInstruction insn, ILAstSites sites, out IrTerminator? terminator)
    {
        terminator = null;
        var m = insn.OpCode;
        if (TryLowerMemoryInstruction(ref ctx, insn) is bool memory) return memory;

        switch (m)
        {
            case ILOpCode.Ldtoken:
                return LoadToken(ref ctx, insn);
            case ILOpCode.Break:
                return true;
            case ILOpCode.Ckfinite:
                if (!ctx.TryPop(insn, out var number, out var numeric)) return false;
                ctx.Ops.Add(new IrRuntimeCall(ctx.Push(numeric), StackType.Float64, RuntimeOp.CheckFinite, [number]));
                return true;
            case ILOpCode.Nop:
            case ILOpCode.Unaligned:
            case ILOpCode.Volatile:
            case ILOpCode.Readonly:
            case ILOpCode.Tail:
                return true;

            case ILOpCode.Ldnull:
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Object), StackType.Object, null));
                return true;

            case ILOpCode.Ldstr:
            {
                var value = ctx.OwnerAssembly.Metadata.GetUserString((UserStringHandle)insn.Reference);
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Object), StackType.Object, value));
                return true;
            }

            case ILOpCode.Ldc_i4_m1:
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Int32), StackType.Int32, -1));
                return true;
            case >= ILOpCode.Ldc_i4_0 and <= ILOpCode.Ldc_i4_8:
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Int32), StackType.Int32, (int)m - (int)ILOpCode.Ldc_i4_0));
                return true;
            case ILOpCode.Ldc_i4_s or ILOpCode.Ldc_i4:
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Int32), StackType.Int32, (int)insn.Integer));
                return true;
            case ILOpCode.Ldc_i8:
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Int64), StackType.Int64, insn.Integer));
                return true;
            case ILOpCode.Ldc_r4:
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Float64, isFloat32: true), StackType.Float64, insn.Single));
                return true;
            case ILOpCode.Ldc_r8:
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Float64, isFloat32: false), StackType.Float64, insn.Double));
                return true;

            case >= ILOpCode.Ldarg_0 and <= ILOpCode.Ldarg_3:
                return LowerLoadArg(ref ctx, (int)m - (int)ILOpCode.Ldarg_0, insn);
            case ILOpCode.Ldarg_s or ILOpCode.Ldarg:
                return LowerLoadArg(ref ctx, (int)insn.Integer, insn);

            case ILOpCode.Ldarga_s or ILOpCode.Ldarga:
                return LowerLoadArgAddr(ref ctx, (int)insn.Integer, insn);

            case ILOpCode.Starg_s or ILOpCode.Starg:
                return LowerStoreArg(ref ctx, insn);

            case >= ILOpCode.Ldloc_0 and <= ILOpCode.Ldloc_3:
                return LowerLoadLocal(ref ctx, (int)m - (int)ILOpCode.Ldloc_0, insn);
            case ILOpCode.Ldloc_s or ILOpCode.Ldloc:
                return LowerLoadLocal(ref ctx, (int)insn.Integer, insn);

            case ILOpCode.Ldloca_s or ILOpCode.Ldloca:
                return LowerLoadLocalAddr(ref ctx, (int)insn.Integer, insn);

            case >= ILOpCode.Stloc_0 and <= ILOpCode.Stloc_3:
                return LowerStoreLocal(ref ctx, (int)m - (int)ILOpCode.Stloc_0, insn);
            case ILOpCode.Stloc_s or ILOpCode.Stloc:
                return LowerStoreLocal(ref ctx, (int)insn.Integer, insn);

            case ILOpCode.Pop:
                // ILReader 把 pop 表示为 Nop，跨块且被丢弃的值没有读取站点。
                return ctx.Stack.Count == 0 || ctx.TryPop(insn, out _, out _);

            case ILOpCode.Dup:
            {
                if (!ctx.TryPop(insn, out var src, out var st)) return false;
                var first = ctx.Push(st);
                var second = ctx.Push(st);
                if (first != src) ctx.Ops.Add(new IrCopy(first, st.Type, src));
                ctx.Ops.Add(new IrCopy(second, st.Type, first));
                return true;
            }

            case ILOpCode.Ceq or ILOpCode.Cgt or ILOpCode.Cgt_un or ILOpCode.Clt or ILOpCode.Clt_un:
            {
                if (!ctx.TryPop(insn, out var right, out _) || !ctx.TryPop(insn, out var left, out var operand)) return false;
                var comparison = m switch
                {
                    ILOpCode.Ceq => IrBinaryOp.Ceq,
                    ILOpCode.Cgt => IrBinaryOp.Cgt,
                    ILOpCode.Cgt_un => IrBinaryOp.CgtUn,
                    ILOpCode.Clt => IrBinaryOp.Clt,
                    _ => IrBinaryOp.CltUn
                };
                ctx.Ops.Add(new IrBinary(ctx.Push(StackType.Int32), operand.Type, comparison, left, right));
                return true;
            }

            case ILOpCode.Neg or ILOpCode.Not:
            {
                if (!ctx.TryPop(insn, out var src, out var st)) return false;
                var uop = m == ILOpCode.Neg ? IrUnaryOp.Neg : IrUnaryOp.Not;
                ctx.Ops.Add(new IrUnary(ctx.Push(st.Type, st.IsFloat32), st.Type, uop, src, st.IsFloat32));
                return true;
            }

            // ILSpy 将 neg 表示为 0 - x，必须先保留上面的一元操作语义（尤其是负零）。
            case var _ when sites.Arithmetic.TryGetValue(insn.NextOffset, out var binary):
            {
                if (!ctx.TryPop(insn, out var right, out _) || !ctx.TryPop(insn, out var left, out _)) return false;
                ctx.Ops.Add(new IrBinary(ctx.Push(binary.Type, binary.IsFloat32), binary.Type,
                    binary.Op, left, right, binary.IsFloat32));
                return true;
            }

            case var _ when NumericConversion.Decode(m) is { } conversion:
                return LowerConv(ref ctx, insn, conversion);

            case ILOpCode.Ldind_i1 or ILOpCode.Ldind_u1 or ILOpCode.Ldind_i2 or ILOpCode.Ldind_u2 or ILOpCode.Ldind_i4 or ILOpCode.Ldind_u4 or
                 ILOpCode.Ldind_i8 or ILOpCode.Ldind_i or ILOpCode.Ldind_r4 or ILOpCode.Ldind_r8 or ILOpCode.Ldind_ref:
                return LowerIndirectLoad(ref ctx, insn);

            case ILOpCode.Stind_i1 or ILOpCode.Stind_i2 or ILOpCode.Stind_i4 or ILOpCode.Stind_i8 or ILOpCode.Stind_i or ILOpCode.Stind_r4 or ILOpCode.Stind_r8 or ILOpCode.Stind_ref:
                return LowerIndirectStore(ref ctx, insn);
            case ILOpCode.Ldobj:
                return LowerLoadObject(ref ctx, insn);
            case ILOpCode.Stobj:
                return LowerStoreObject(ref ctx, insn);

            case ILOpCode.Ldsfld:
            case ILOpCode.Stsfld:
            case ILOpCode.Ldsflda:
            case ILOpCode.Ldfld:
            case ILOpCode.Stfld:
            case ILOpCode.Ldflda:
                return LowerFieldAccess(ref ctx, insn);
            case ILOpCode.Newobj or ILOpCode.Call or ILOpCode.Callvirt or ILOpCode.Ldftn or ILOpCode.Ldvirtftn:
                return LowerInvocation(ref ctx, insn, sites);
            case ILOpCode.Initobj:
                return LowerInitObj(ref ctx, insn);
            case ILOpCode.Newarr:
                return LowerNewArr(ref ctx, insn);
            case ILOpCode.Ldlen:
            {
                if (!ctx.TryPop(insn, out var arrSlot, out _)) return false;
                ctx.Ops.Add(new IrArrayLength(ctx.Push(StackType.NativeInt), arrSlot));
                return true;
            }
            case ILOpCode.Ldelem_i1 or ILOpCode.Ldelem_u1 or ILOpCode.Ldelem_i2 or ILOpCode.Ldelem_u2 or ILOpCode.Ldelem_i4 or ILOpCode.Ldelem_u4 or
                 ILOpCode.Ldelem_i8 or ILOpCode.Ldelem_i or ILOpCode.Ldelem_r4 or ILOpCode.Ldelem_r8 or ILOpCode.Ldelem_ref:
            case ILOpCode.Ldelem:
                return LowerArrayLoad(ref ctx, insn);
            case ILOpCode.Stelem_i1 or ILOpCode.Stelem_i2 or ILOpCode.Stelem_i4 or ILOpCode.Stelem_i8 or ILOpCode.Stelem_i or ILOpCode.Stelem_r4 or ILOpCode.Stelem_r8 or ILOpCode.Stelem_ref:
            case ILOpCode.Stelem:
                return LowerArrayStore(ref ctx, insn);
            case ILOpCode.Ldelema:
                return LowerArrayAddress(ref ctx, insn);
            case ILOpCode.Box or ILOpCode.Unbox or ILOpCode.Unbox_any or ILOpCode.Isinst or ILOpCode.Castclass:
                return LowerTypeOperation(ref ctx, insn);
            default:
                return LowerTerminator(ref ctx, insn, out terminator);
        }
    }

    private static bool LowerStoreArg(ref LowerContext ctx, IlInstruction insn)
    {
        var index = (int)insn.Integer;
        if (index < 0 || index >= ctx.Parameters.Length)
            return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 参数索引 {index} 越界。");
        if (!ctx.TryPop(insn, out var src, out var srcState)) return false;
        var p = ctx.Parameters[index];
        ctx.Ops.Add(new IrStoreArg(index, p.Name, src, srcState.Type, p.IsValueType));
        return true;
    }

    private static bool LowerLoadArg(ref LowerContext ctx, int index, IlInstruction insn)
    {
        if (index < 0 || index >= ctx.Parameters.Length)
            return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 参数索引 {index} 越界。");
        var p = ctx.Parameters[index];
        var clone = (p.IsValueType || TypeFacts.IsInlineArray(ctx.Set, p.Type, ctx.Formatter)) &&
                    !(ctx.IsInstance && index == 0);
        ctx.Ops.Add(new IrLoadArg(ctx.Push(p.StackType, p.IsFloat32, p.IsValueType, isDirectRef: ctx.IsInstance && index == 0 && p.IsValueType, exactType: p.Type), p.StackType, index, p.Name, clone));
        return true;
    }

    private static bool LowerLoadLocal(ref LowerContext ctx, int index, IlInstruction insn)
    {
        if (index < 0 || index >= ctx.Locals.Length)
            return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 局部变量索引 {index} 越界。");
        var l = ctx.Locals[index];
        var clone = l.IsValueType || TypeFacts.IsInlineArray(ctx.Set, l.Type, ctx.Formatter);
        ctx.Ops.Add(new IrLoadLocal(ctx.Push(l.StackType, l.IsFloat32, l.IsValueType, exactType: l.Type), l.StackType, index, clone));
        return true;
    }

    private static bool LowerStoreLocal(ref LowerContext ctx, int index, IlInstruction insn)
    {
        if (index < 0 || index >= ctx.Locals.Length)
            return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 局部变量索引 {index} 越界。");
        if (!ctx.TryPop(insn, out var src, out _)) return false;
        var l = ctx.Locals[index];
        ctx.Ops.Add(new IrStoreLocal(index, src, l.StackType,
            l.IsValueType || TypeFacts.IsInlineArray(ctx.Set, l.Type, ctx.Formatter)));
        return true;
    }

    private static bool LowerLoadArgAddr(ref LowerContext ctx, int index, IlInstruction insn)
    {
        if (index < 0 || index >= ctx.Parameters.Length)
            return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 参数索引 {index} 越界。");
        var p = ctx.Parameters[index];
        if (p.IsValueType && IsDirectStructReceiverConsumer(ctx.NextInstruction))
        {
            ctx.Ops.Add(new IrLoadArg(ctx.Push(StackType.ManagedRef, isDirectRef: true, exactType: p.Type), StackType.ManagedRef, index, p.Name, NeedsClone: false));
            return true;
        }
        ctx.Ops.Add(new IrMakeRef(ctx.Push(StackType.ManagedRef, exactType: p.Type), new IrNamedReferenceTarget(p.Name), p.Marshal) { NeedsClone = p.IsValueType });
        return true;
    }

    private static bool LowerLoadLocalAddr(ref LowerContext ctx, int index, IlInstruction insn)
    {
        if (index < 0 || index >= ctx.Locals.Length)
            return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 局部变量索引 {index} 越界。");
        var l = ctx.Locals[index];
        if (l.IsValueType && IsDirectStructReceiverConsumer(ctx.NextInstruction))
        {
            ctx.Ops.Add(new IrLoadLocal(ctx.Push(StackType.ManagedRef, isDirectRef: true, exactType: l.Type), StackType.ManagedRef, index, NeedsClone: false));
            return true;
        }
        ctx.Ops.Add(new IrMakeRef(ctx.Push(StackType.ManagedRef, exactType: l.Type), new IrLocalReferenceTarget(index), l.Marshal) { NeedsClone = l.IsValueType });
        return true;
    }

    private static bool IsDirectStructReceiverConsumer(IlInstruction? next)
        // A call can consume the address as its last byref argument. Delay
        // direct receiver selection until the resolved call is available.
        => next is not null && next.OpCode is ILOpCode.Ldfld or ILOpCode.Stfld or ILOpCode.Constrained;

    private static bool LowerConv(ref LowerContext ctx, IlInstruction insn, NumericConversion conversion)
    {
        if (!ctx.TryPop(insn, out var src, out var sState)) return false;
        var kind = conversion.Kind;
        var targetType = conversion.Stack;
        bool isF32 = kind == IrConvKind.R4;
        if (targetType == StackType.NativeInt && sState.Type == StackType.ManagedRef)
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(targetType), targetType, RuntimeOp.MemoryPinnedReference, [src]));
        else ctx.Ops.Add(new IrConv(ctx.Push(targetType, isF32), targetType, kind, src, sState.Type));
        return true;
    }
}
