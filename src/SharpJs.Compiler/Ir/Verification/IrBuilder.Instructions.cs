using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static bool TryLowerInstruction(ref LowerContext ctx, IlInstruction insn, ILAstSession.MethodInput input, out IrTerminator? terminator)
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
                var number = ctx.Pop(out var numeric);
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
                // ldstr 的栈类别是引用，但实际类型恒为 string。保留它供 stelem.ref 等写入验证使用。
                var slot = ctx.Push(StackType.Object, exactType: PrimitiveSignature.Decode(PrimitiveTypeCode.String));
                ctx.Ops.Add(new IrLoadConst(slot, StackType.Object, value));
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
                return LowerLoadArg(ref ctx, (int)m - (int)ILOpCode.Ldarg_0);
            case ILOpCode.Ldarg_s or ILOpCode.Ldarg:
                return LowerLoadArg(ref ctx, (int)insn.Integer);

            case ILOpCode.Ldarga_s or ILOpCode.Ldarga:
                return LowerLoadArgAddr(ref ctx, (int)insn.Integer);

            case ILOpCode.Starg_s or ILOpCode.Starg:
                return LowerStoreArg(ref ctx, insn);

            case >= ILOpCode.Ldloc_0 and <= ILOpCode.Ldloc_3:
                return LowerLoadLocal(ref ctx, (int)m - (int)ILOpCode.Ldloc_0);
            case ILOpCode.Ldloc_s or ILOpCode.Ldloc:
                return LowerLoadLocal(ref ctx, (int)insn.Integer);

            case ILOpCode.Ldloca_s or ILOpCode.Ldloca:
                return LowerLoadLocalAddr(ref ctx, (int)insn.Integer);

            case >= ILOpCode.Stloc_0 and <= ILOpCode.Stloc_3:
                return LowerStoreLocal(ref ctx, (int)m - (int)ILOpCode.Stloc_0);
            case ILOpCode.Stloc_s or ILOpCode.Stloc:
                return LowerStoreLocal(ref ctx, (int)insn.Integer);

            case ILOpCode.Pop:
                // ILReader 把 pop 表示为 Nop，跨块且被丢弃的值没有读取站点。
                if (ctx.Stack.Count != 0) ctx.Pop();
                return true;

            case ILOpCode.Dup:
            {
                var st = ctx.Peek(1);
                var first = ctx.Stack.Count - 1;
                ctx.Ops.Add(new IrCopy(ctx.Push(st), st.Type, first));
                return true;
            }

            case ILOpCode.Ceq or ILOpCode.Cgt or ILOpCode.Cgt_un or ILOpCode.Clt or ILOpCode.Clt_un:
            {
                var right = ctx.Pop();
                var left = ctx.Pop(out var operand);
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
                var src = ctx.Pop(out var st);
                var uop = m == ILOpCode.Neg ? IrUnaryOp.Neg : IrUnaryOp.Not;
                ctx.Ops.Add(new IrUnary(ctx.Push(st.Type, st.IsFloat32), st.Type, uop, src, st.IsFloat32));
                return true;
            }

            // ILSpy 将 neg 表示为 0 - x，必须先保留上面的一元操作语义（尤其是负零）。
            case var _ when input.Sites.Arithmetic.TryGetValue(insn.NextOffset, out var binary):
            {
                var right = ctx.Pop();
                var left = ctx.Pop();
                ctx.Ops.Add(new IrBinary(ctx.Push(binary.Type, binary.IsFloat32), binary.Type,
                    binary.Op, left, right, binary.IsFloat32));
                return true;
            }

            case var _ when NumericConversion.Decode(m) is { } conversion:
                return LowerConv(ref ctx, conversion);

            case ILOpCode.Ldobj or ILOpCode.Ldind_i1 or ILOpCode.Ldind_u1 or ILOpCode.Ldind_i2 or ILOpCode.Ldind_u2 or ILOpCode.Ldind_i4 or ILOpCode.Ldind_u4 or
                 ILOpCode.Ldind_i8 or ILOpCode.Ldind_i or ILOpCode.Ldind_r4 or ILOpCode.Ldind_r8 or ILOpCode.Ldind_ref:
                return LowerIndirectLoad(ref ctx, insn);

            case ILOpCode.Stobj or ILOpCode.Stind_i1 or ILOpCode.Stind_i2 or ILOpCode.Stind_i4 or ILOpCode.Stind_i8 or ILOpCode.Stind_i or ILOpCode.Stind_r4 or ILOpCode.Stind_r8 or ILOpCode.Stind_ref:
                return LowerIndirectStore(ref ctx, insn);

            case ILOpCode.Ldsfld:
            case ILOpCode.Stsfld:
            case ILOpCode.Ldsflda:
            case ILOpCode.Ldfld:
            case ILOpCode.Stfld:
            case ILOpCode.Ldflda:
                return LowerFieldAccess(ref ctx, insn);
            case ILOpCode.Newobj or ILOpCode.Call or ILOpCode.Callvirt or ILOpCode.Ldftn or ILOpCode.Ldvirtftn:
                return LowerInvocation(ref ctx, insn, input);
            case ILOpCode.Initobj:
                return LowerInitObj(ref ctx, insn);
            case ILOpCode.Newarr:
                return LowerNewArr(ref ctx, insn);
            case ILOpCode.Ldlen:
            {
                var arrSlot = ctx.Pop();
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
                return LowerTerminator(ref ctx, insn, input.Sites.ClosedJump(insn.NextOffset), out terminator);
        }
    }

    private static bool LowerStoreArg(ref LowerContext ctx, IlInstruction insn)
    {
        var index = (int)insn.Integer;
        var p = ctx.Parameter(index);
        var src = ctx.Pop(out var srcState);
        ctx.Ops.Add(new IrStoreArg(index, p.Name, src, srcState.Type, p.IsValueType));
        return true;
    }

    private static bool LowerLoadArg(ref LowerContext ctx, int index)
    {
        var p = ctx.Parameter(index);
        // 结构体的隐式首参是托管地址。仅在使用点确定为即时成员访问后才可直接借用实例。
        if (ctx.IsInstance && index == 0 && p.IsValueType)
        {
            ctx.Ops.Add(new IrMakeRef(ctx.Push(StackType.ManagedRef, isStruct: true, exactType: p.Type),
                new IrThisReferenceTarget(), p.Marshal) { NeedsClone = true });
            return true;
        }
        ctx.Ops.Add(new IrLoadArg(ctx.Push(p.StackType, p.IsFloat32, p.IsValueType, exactType: p.Type), p.StackType, index, p.Name, p.IsValueType));
        return true;
    }

    private static bool LowerLoadLocal(ref LowerContext ctx, int index)
    {
        var l = ctx.Local(index);
        ctx.Ops.Add(new IrLoadLocal(ctx.Push(l.StackType, l.IsFloat32, l.IsValueType, exactType: l.Type), l.StackType, index, l.IsValueType));
        return true;
    }

    private static bool LowerStoreLocal(ref LowerContext ctx, int index)
    {
        var l = ctx.Local(index);
        var src = ctx.Pop();
        ctx.Ops.Add(new IrStoreLocal(index, src, l.StackType, l.IsValueType));
        return true;
    }

    private static bool LowerLoadArgAddr(ref LowerContext ctx, int index)
    {
        var p = ctx.Parameter(index);
        ctx.Ops.Add(new IrMakeRef(ctx.Push(StackType.ManagedRef, isStruct: p.IsValueType, exactType: p.Type),
            new IrParameterReferenceTarget(index), p.Marshal)
            { NeedsClone = p.IsValueType, ValueStorage = ValueStorage(ref ctx, p.Type, p.IsValueType) });
        return true;
    }

    private static bool LowerLoadLocalAddr(ref LowerContext ctx, int index)
    {
        var l = ctx.Local(index);
        ctx.Ops.Add(new IrMakeRef(ctx.Push(StackType.ManagedRef, isStruct: l.IsValueType, exactType: l.Type),
            new IrLocalReferenceTarget(index), l.Marshal)
            { NeedsClone = l.IsValueType, ValueStorage = ValueStorage(ref ctx, l.Type, l.IsValueType) });
        return true;
    }

    private static bool LowerConv(ref LowerContext ctx, NumericConversion conversion)
    {
        var src = ctx.Pop(out var sState);
        var kind = conversion.Kind;
        var targetType = conversion.Stack;
        bool isF32 = kind == IrConvKind.R4;
        // conv.r.un 的中间 F 不要求 binary64 舍入。仅直接相邻且使用同一栈槽时
        // 传回最终精度，显式 conv.r8、存储或控制流汇合都是可观察的精度边界。
        // 此处先登记，依赖收集与后续 ILAst 折叠因此能选到同一个运行时实现。
        if (isF32 && ctx.Ops is [.., IrConv { Kind: IrConvKind.RUn } previous] && previous.Slot == src)
            ctx.Ops[^1] = previous with { RoundToSingle = true };
        if (targetType == StackType.NativeInt && sState.Type == StackType.ManagedRef)
        {
            var element = DereferenceReceiver(sState.ExactType);
            // 局部、参数和字段的引用单元没有元素步长。即使是标量也要保留布局，
            // 这样指针的部分写入才能与原位置的 getter/setter 同步。
            var storage = element == null ? null : ctx.Session.Storage(element);
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(targetType), targetType, RuntimeOp.MemoryPinnedReference, [src])
                { Storage = storage });
        }
        else ctx.Ops.Add(new IrConv(ctx.Push(targetType, isF32), targetType, kind, src, sState.Type));
        return true;
    }
}
