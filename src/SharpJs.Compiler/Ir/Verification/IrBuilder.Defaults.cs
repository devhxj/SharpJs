using System.Collections.Immutable;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static bool LowerInitObj(ref LowerContext ctx, IlInstruction insn)
    {
        var typeInfo = OperandType(ref ctx, insn);
        if (ctx.Stack.Count == 0) return ctx.TryPop(insn, out _, out _);
        var targetSlot = ctx.Stack.Count - 1;
        var targetState = ctx.Stack[targetSlot];
        var plan = DefaultValuePlan.Resolve(ctx.Set, ctx.Formatter, ctx.Bindings, typeInfo);
        if (plan.Factory != null || plan.Runtime != null || plan.IsTuple || plan.InlineArrayLength != null ||
            NullableTypeInfo.IsNullable(typeInfo) || TypeFacts.IsPrimitiveValueType(typeInfo) ||
            BindingTable.IsRuntimeProjection(ctx.Set, typeInfo) || TypeFacts.EnumStorage(ctx.Set, typeInfo, ctx.Formatter) != null)
        {
            return PushDefault(ref ctx, insn, typeInfo, plan) && StoreConstructedValue(ref ctx, insn, typeInfo);
        }
        ctx.Stack.RemoveAt(targetSlot);
        if (!TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, typeInfo, out var asm, out var def))
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} initobj 未解析类型：{typeInfo.Display}。");
        ctx.Ops.Add(new IrInitObj(targetSlot, TypePlan.InternalTypeJsName(asm, def, typeInfo.Args), !targetState.IsDirectRef));
        return true;
    }

    private static bool PushDefault(ref LowerContext ctx, IlInstruction insn, TypeInfo type) =>
        PushDefault(ref ctx, insn, type, DefaultValuePlan.Resolve(ctx.Set, ctx.Formatter, ctx.Bindings, type));

    private static bool PushDefault(ref LowerContext ctx, IlInstruction insn, TypeInfo type, DefaultValuePlan plan)
    {
        if (plan.Factory is { } factory)
            return LowerBindingCall(ref ctx, insn, factory, factory.FullSignature, [], type, isConstructor: true);
        if (plan.IsTuple)
        {
            var operands = new int[10];
            operands[0] = LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(type));
            operands[1] = LiteralArgument(ref ctx, plan.Inputs.Length);
            int pad = LiteralArgument(ref ctx, null);
            for (int i = 0; i < 8; i++)
            {
                if (i >= plan.Inputs.Length) operands[i + 2] = pad;
                else if (!PushDefault(ref ctx, insn, plan.Inputs[i]) ||
                    !ctx.TryPop(insn, out operands[i + 2], out _)) return false;
                else if (i + 1 < plan.Inputs.Length)
                {
                    // Preserve this value while the next default reuses its stack slot.
                    int temp = ctx.TemporarySlot;
                    ctx.Ops.Add(new IrCopy(temp, StorageStack(ctx.Set, ctx.Formatter, plan.Inputs[i]), operands[i + 2]));
                    operands[i + 2] = temp;
                }
            }
            AddRuntime(ref ctx, RuntimeOp.TupleCreate, operands, StackType.ValueType, type);
            return true;
        }
        if (TypeFacts.EnumStorage(ctx.Set, type, ctx.Formatter) is { } underlying)
            return PushDefault(ref ctx, insn, underlying);
        if (plan.Runtime is { } runtime)
        {
            ImmutableArray<int> arguments = [];
            if (runtime.ArgumentIndex >= 0)
            {
                if (plan.Inputs is not [var input])
                    return ctx.Error(DiagnosticIds.UnmappedApi, $"默认值工厂缺少类型参数：{type.Display}。");
                if (!PushDefault(ref ctx, insn, input) ||
                    !ctx.TryPop(insn, out var argument, out _)) return false;
                arguments = [argument];
            }
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object), StackType.Object, runtime.Operation, arguments));
        }
        else if (plan.InlineArrayLength is { } length)
            return PushInlineArrayDefault(ref ctx, insn, type, length, plan.Inputs.FirstOrDefault());
        else if (TypeFacts.IsStructType(ctx.Set, type, ctx.Formatter) &&
                 TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, type, out var asm, out var def))
            ctx.Ops.Add(new IrInitObj(ctx.Push(StackType.ValueType, isStruct: true), TypePlan.InternalTypeJsName(asm, def, type.Args), false));
        else
        {
            object? zero = MarshallingTable.For(type).Kind switch
            {
                ValueKind.Int64 or ValueKind.UInt64 or ValueKind.NativeInt or ValueKind.NativeUInt => 0L,
                ValueKind.Boolean => false,
                ValueKind.Int32 or ValueKind.UInt32 or ValueKind.Char or ValueKind.Float32 or ValueKind.Float64 => 0,
                _ => null,
            };
            var stackType = StackTypeOf(type);
            ctx.Ops.Add(new IrLoadConst(ctx.Push(stackType), stackType, zero));
        }
        return true;
    }

    // 递归构造元素期间需保留外层布局的长度和复制标记，否则嵌套数组的默认值会覆盖外层操作数。
    private static bool PushInlineArrayDefault(ref LowerContext ctx, IlInstruction insn, TypeInfo type,
        int length, TypeInfo? elementType)
    {
        var lengthSlot = ctx.Push(StackType.Int32);
        ctx.Ops.Add(new IrLoadConst(lengthSlot, StackType.Int32, length));
        if (elementType is null)
            return ctx.Error(DiagnosticIds.UnmappedApi, $"无法读取内联数组元素类型：{type.Display}。");
        var cloneElements = TypeFacts.IsStructType(ctx.Set, elementType, ctx.Formatter) ||
                            TypeFacts.IsInlineArray(ctx.Set, elementType, ctx.Formatter);
        var cloneSlot = ctx.Push(StackType.Int32);
        ctx.Ops.Add(new IrLoadConst(cloneSlot, StackType.Int32, cloneElements));
        if (!PushDefault(ref ctx, insn, elementType) ||
            !ctx.TryPop(insn, out var defaultValue, out _) ||
            !ctx.TryPop(insn, out _, out _) ||
            !ctx.TryPop(insn, out _, out _))
            return ctx.Error(DiagnosticIds.UnmappedApi, $"无法生成内联数组元素默认值：{type.Display}。");
        ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object), StackType.Object,
            RuntimeOp.InlineArrayCreate, [lengthSlot, defaultValue, cloneSlot]));
        return true;
    }
}
