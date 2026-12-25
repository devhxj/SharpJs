using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static bool TryLowerInstruction(ref LowerContext ctx, IlInstruction insn, out IrTerminator? terminator)
    {
        terminator = null;
        var m = insn.OpCode.Mnemonic;
        if (TryLowerMemoryInstruction(ref ctx, insn) is bool memory) return memory;

        switch (m)
        {
            case "ldtoken":
                return LoadToken(ref ctx, insn);
            case "break":
                return true;
            case "ckfinite":
                if (!ctx.TryPop(insn, out var number, out var numeric)) return false;
                if (numeric.Type != StackType.Float64)
                    return ctx.Error(DiagnosticIds.UnsupportedIL, $"ckfinite requires a floating point operand at IL_{insn.Offset:X4}.");
                ctx.Ops.Add(new IrRuntimeCall(ctx.Push(numeric), StackType.Float64, RuntimeOp.CheckFinite, [number]));
                return true;
            case "nop":
            case "volatile.":
            case "readonly.":
            case "tail.":
                return true;

            case "ldnull":
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Object), StackType.Object, null));
                return true;

            case "ldstr":
            {
                var value = ctx.OwnerAssembly.Metadata.GetUserString(MetadataTokens.UserStringHandle(insn.Operand.Token));
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Object), StackType.Object, value));
                return true;
            }

            case "ldc.i4.m1":
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Int32), StackType.Int32, -1));
                return true;
            case "ldc.i4.0" or "ldc.i4.1" or "ldc.i4.2" or "ldc.i4.3" or "ldc.i4.4" or "ldc.i4.5" or "ldc.i4.6" or "ldc.i4.7" or "ldc.i4.8":
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Int32), StackType.Int32, m[^1] - '0'));
                return true;
            case "ldc.i4.s" or "ldc.i4":
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Int32), StackType.Int32, (int)insn.Operand.Integer));
                return true;
            case "ldc.i8":
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Int64), StackType.Int64, insn.Operand.Integer));
                return true;
            case "ldc.r4":
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Float64, isFloat32: true), StackType.Float64, (float)insn.Operand.Float));
                return true;
            case "ldc.r8":
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Float64, isFloat32: false), StackType.Float64, insn.Operand.Float));
                return true;

            case "ldarg.0" or "ldarg.1" or "ldarg.2" or "ldarg.3":
                return LowerLoadArg(ref ctx, m[^1] - '0', insn);
            case "ldarg.s" or "ldarg":
                return LowerLoadArg(ref ctx, (int)insn.Operand.Integer, insn);

            case "ldarga.s" or "ldarga":
                return LowerLoadArgAddr(ref ctx, (int)insn.Operand.Integer, insn);

            case "starg.s" or "starg":
                return LowerStoreArg(ref ctx, insn);

            case "ldloc.0" or "ldloc.1" or "ldloc.2" or "ldloc.3":
                return LowerLoadLocal(ref ctx, m[^1] - '0', insn);
            case "ldloc.s" or "ldloc":
                return LowerLoadLocal(ref ctx, (int)insn.Operand.Integer, insn);

            case "ldloca.s" or "ldloca":
                return LowerLoadLocalAddr(ref ctx, (int)insn.Operand.Integer, insn);

            case "stloc.0" or "stloc.1" or "stloc.2" or "stloc.3":
                return LowerStoreLocal(ref ctx, m[^1] - '0', insn);
            case "stloc.s" or "stloc":
                return LowerStoreLocal(ref ctx, (int)insn.Operand.Integer, insn);

            case "pop":
                return ctx.TryPop(insn, out _, out _);

            case "dup":
            {
                if (!ctx.TryPop(insn, out var src, out var st)) return false;
                var first = ctx.Push(st);
                var second = ctx.Push(st);
                if (first != src) ctx.Ops.Add(new IrCopy(first, st.Type, src));
                ctx.Ops.Add(new IrCopy(second, st.Type, first));
                return true;
            }

            case "add" or "sub" or "mul" or "div" or "div.un" or "rem" or "rem.un" or
                 "add.ovf" or "add.ovf.un" or "sub.ovf" or "sub.ovf.un" or "mul.ovf" or "mul.ovf.un" or
                 "and" or "or" or "xor":
                return LowerBinary(ref ctx, insn, ParseBinaryOp(m));

            case "shl" or "shr" or "shr.un":
                return LowerShift(ref ctx, insn, ParseBinaryOp(m));

            case "ceq" or "cgt" or "cgt.un" or "clt" or "clt.un":
                return LowerCompare(ref ctx, insn, ParseBinaryOp(m));

            case "neg" or "not":
            {
                if (!ctx.TryPop(insn, out var src, out var st)) return false;
                var uop = m == "neg" ? IrUnaryOp.Neg : IrUnaryOp.Not;
                ctx.Ops.Add(new IrUnary(ctx.Push(st.Type, st.IsFloat32), st.Type, uop, src, st.IsFloat32));
                return true;
            }

            case var _ when NumericConversion.Decode(m) is { } conversion:
                return LowerConv(ref ctx, insn, conversion);

            case "ldind.i1" or "ldind.u1" or "ldind.i2" or "ldind.u2" or "ldind.i4" or "ldind.u4" or
                 "ldind.i8" or "ldind.i" or "ldind.r4" or "ldind.r8" or "ldind.ref":
                return LowerIndirectLoad(ref ctx, insn);

            case "stind.i1" or "stind.i2" or "stind.i4" or "stind.i8" or "stind.i" or "stind.r4" or "stind.r8" or "stind.ref":
                return LowerIndirectStore(ref ctx, insn);
            case "ldobj":
                return LowerLoadObject(ref ctx, insn);
            case "stobj":
                return LowerStoreObject(ref ctx, insn);

            case "ldsfld":
            case "stsfld":
            case "ldsflda":
            case "ldfld":
            case "stfld":
            case "ldflda":
                return LowerFieldAccess(ref ctx, insn);
            case "newobj" or "call" or "callvirt":
                return LowerInvocation(ref ctx, insn);
            case "initobj":
                return LowerInitObj(ref ctx, insn);
            case "newarr":
                return LowerNewArr(ref ctx, insn);
            case "ldlen":
            {
                if (!ctx.TryPop(insn, out var arrSlot, out _)) return false;
                ctx.Ops.Add(new IrArrayLength(ctx.Push(StackType.NativeInt), arrSlot));
                return true;
            }
            case "ldelem.i1" or "ldelem.u1" or "ldelem.i2" or "ldelem.u2" or "ldelem.i4" or "ldelem.u4" or
                 "ldelem.i8" or "ldelem.i" or "ldelem.r4" or "ldelem.r8" or "ldelem.ref":
            case "ldelem":
                return LowerArrayLoad(ref ctx, insn);
            case "stelem.i1" or "stelem.i2" or "stelem.i4" or "stelem.i8" or "stelem.i" or "stelem.r4" or "stelem.r8" or "stelem.ref":
            case "stelem":
                return LowerArrayStore(ref ctx, insn);
            case "ldelema":
                return LowerArrayAddress(ref ctx, insn);
            case "box" or "unbox" or "unbox.any" or "isinst" or "castclass":
                return LowerTypeOperation(ref ctx, insn);
            case "ldftn":
                return LowerLoadFunction(ref ctx, insn, isVirtual: false);
            case "ldvirtftn":
                return LowerLoadFunction(ref ctx, insn, isVirtual: true);

            default:
                return LowerTerminator(ref ctx, insn, out terminator);
        }
    }

    private static bool LowerStoreArg(ref LowerContext ctx, IlInstruction insn)
    {
        var index = (int)insn.Operand.Integer;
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
        => next is not null && next.OpCode.Mnemonic is "ldfld" or "stfld" or "constrained.";

    private static bool LowerBinary(ref LowerContext ctx, IlInstruction insn, IrBinaryOp op)
    {
        if (!ctx.TryPop(insn, out var right, out var rState) || !ctx.TryPop(insn, out var left, out var lState)) return false;
        if ((lState.Type, rState.Type) is (StackType.NativeInt, StackType.Int32) or (StackType.Int32, StackType.NativeInt))
        {
            ctx.Ops.Add(new IrBinary(ctx.Push(StackType.NativeInt), StackType.NativeInt, op, left, right));
            return true;
        }
        if (lState.Type != rState.Type)
            return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} ({insn.OpCode.Mnemonic}) 操作数栈类型不兼容（{lState.Type}, {rState.Type}）。");
        var isF32 = lState.Type == StackType.Float64 && (lState.IsFloat32 || rState.IsFloat32);
        ctx.Ops.Add(new IrBinary(ctx.Push(lState.Type, isF32), lState.Type, op, left, right, isF32));
        return true;
    }

    private static bool LowerShift(ref LowerContext ctx, IlInstruction insn, IrBinaryOp op)
    {
        if (!ctx.TryPop(insn, out var amount, out _) || !ctx.TryPop(insn, out var value, out var vState)) return false;
        ctx.Ops.Add(new IrBinary(ctx.Push(vState.Type), vState.Type, op, value, amount));
        return true;
    }

    private static bool LowerCompare(ref LowerContext ctx, IlInstruction insn, IrBinaryOp op)
    {
        if (!ctx.TryPop(insn, out var right, out _) || !ctx.TryPop(insn, out var left, out var lState)) return false;
        ctx.Ops.Add(new IrBinary(ctx.Push(StackType.Int32), lState.Type, op, left, right));
        return true;
    }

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

    private static IrBinaryOp ParseBinaryOp(string m) => m switch
    {
        "add" => IrBinaryOp.Add, "sub" => IrBinaryOp.Sub, "mul" => IrBinaryOp.Mul,
        "div" => IrBinaryOp.Div, "div.un" => IrBinaryOp.DivUn, "rem" => IrBinaryOp.Rem, "rem.un" => IrBinaryOp.RemUn,
        "add.ovf" => IrBinaryOp.AddOvf, "add.ovf.un" => IrBinaryOp.AddOvfUn,
        "sub.ovf" => IrBinaryOp.SubOvf, "sub.ovf.un" => IrBinaryOp.SubOvfUn,
        "mul.ovf" => IrBinaryOp.MulOvf, "mul.ovf.un" => IrBinaryOp.MulOvfUn,
        "and" => IrBinaryOp.And, "or" => IrBinaryOp.Or, "xor" => IrBinaryOp.Xor,
        "shl" => IrBinaryOp.Shl, "shr" => IrBinaryOp.Shr, "shr.un" => IrBinaryOp.ShrUn,
        "ceq" => IrBinaryOp.Ceq, "cgt" => IrBinaryOp.Cgt, "cgt.un" => IrBinaryOp.CgtUn,
        "clt" => IrBinaryOp.Clt, _ => IrBinaryOp.CltUn,
    };
}
