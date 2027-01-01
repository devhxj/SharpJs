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
        // 原生 initobj 直接清零整个布局（包括填充），不构造 JS 实例或调用 ref.set。
        if (ctx.Stack[^1].Type == StackType.NativeInt)
        {
            if (ctx.Session.Storage(typeInfo) is not { Size: var size })
                return ctx.Error(DiagnosticIds.UnsupportedIL, $"无法按原生地址初始化 {typeInfo.Display}。");
            var pointer = ctx.Pop();
            var zero = LiteralArgument(ref ctx, 0);
            var count = LiteralArgument(ref ctx, size);
            ctx.Ops.Add(new IrRuntimeCall(null, null, RuntimeOp.MemoryBlockInit, [pointer, zero, count]));
            return true;
        }
        var plan = DefaultValuePlan.Resolve(ctx.Set, ctx.Formatter, ctx.Bindings, typeInfo);
        if (plan.Factory != null || plan.Operation != null || plan.Error != null ||
            NullableTypeInfo.IsNullable(typeInfo) || TypeFacts.IsPrimitiveValueType(typeInfo) ||
            BindingTable.IsRuntimeProjection(ctx.Set, typeInfo) || ctx.Formatter.EnumStorage(typeInfo) != null)
        {
            return PushDefault(ref ctx, insn, typeInfo, plan) && StoreConstructedValue(ref ctx, typeInfo);
        }
        // 泛型 default(T) 在闭合成引用类型后仍然是 initobj。它把 null 写入地址，
        // 不分配对象。特别是 Roslyn 会用 default(T) 判断约束调用是否要保存接收者。
        if (FrameworkTypeInfo.IsObject(ctx.Set, ctx.OwnerAssembly, typeInfo) ||
            FrameworkTypeInfo.IsString(ctx.Set, ctx.OwnerAssembly, typeInfo) ||
            TypeShapeInfo.TryGetArray(typeInfo, out _, out _))
            return PushDefault(ref ctx, insn, typeInfo, plan) && StoreConstructedValue(ref ctx, typeInfo);
        if (!TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, typeInfo, out var asm, out var def))
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} initobj 未解析类型：{typeInfo.Display}。");
        if (!TypeFacts.IsValueTypeDefinition(ctx.Set, asm, def, ctx.Formatter))
            return PushDefault(ref ctx, insn, typeInfo, plan) && StoreConstructedValue(ref ctx, typeInfo);
        var targetSlot = ctx.Pop();
        ctx.Ops.Add(new IrInitObj(targetSlot, TypePlan.InternalTypeKey(asm, def, typeInfo.Args), IsRefCell: true));
        return true;
    }

    private static bool PushDefault(ref LowerContext ctx, IlInstruction insn, TypeInfo type) =>
        PushDefault(ref ctx, insn, type, DefaultValuePlan.Resolve(ctx.Set, ctx.Formatter, ctx.Bindings, type));

    /// <summary>按工厂参数顺序展开子值。协议常量只占临时槽，子值留在栈上直到所有实参准备好。</summary>
    private static bool PushDefault(ref LowerContext ctx, IlInstruction insn, TypeInfo type, DefaultValuePlan plan)
    {
        if (plan.Error is { } error) return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} {error}");
        if (plan.Factory is { } factory)
        {
            foreach (var argument in plan.Arguments)
                if (!PushDefault(ref ctx, insn, argument.Type!)) return false;
            return LowerBindingCall(ref ctx, insn, factory, factory.FullSignature,
                plan.Arguments.IsEmpty ? [] : type.Args, type, isConstructor: true);
        }
        if (plan.Operation is { } operation)
        {
            var start = ctx.Stack.Count;
            var operands = new int[plan.Arguments.Length];
            for (int i = 0; i < operands.Length; i++)
            {
                var argument = plan.Arguments[i];
                if (argument.Type is { } input)
                {
                    operands[i] = ctx.Stack.Count;
                    if (!PushDefault(ref ctx, insn, input)) return false;
                }
                else operands[i] = LiteralArgument(ref ctx, argument.Constant);
            }
            ctx.Stack.RemoveRange(start, ctx.Stack.Count - start);
            var stack = TypeFacts.NeedsValueCopy(ctx.Set, type, ctx.Formatter) ? StackType.ValueType : StackType.Object;
            AddRuntime(ref ctx, operation, operands, stack, type);
        }
        else if (ctx.Formatter.EnumStorage(type) is { } underlying)
            return PushDefault(ref ctx, insn, underlying);
        else if (TypeFacts.IsStructType(ctx.Set, type, ctx.Formatter) &&
                 TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, type, out var asm, out var def))
            ctx.Ops.Add(new IrInitObj(ctx.Push(StackType.ValueType, isStruct: true), TypePlan.InternalTypeKey(asm, def, type.Args), false));
        else
        {
            object? zero = MarshallingTable.Storage(type, ctx.Formatter).Kind switch
            {
                ValueKind.Int64 or ValueKind.UInt64 => 0L,
                ValueKind.NativeInt or ValueKind.NativeUInt => 0,
                ValueKind.Boolean => false,
                ValueKind.Int32 or ValueKind.UInt32 or ValueKind.Char or ValueKind.Float32 or ValueKind.Float64 => 0,
                _ => null,
            };
            var stackType = StackTypeOf(type);
            ctx.Ops.Add(new IrLoadConst(ctx.Push(stackType), stackType, zero));
        }
        return true;
    }
}
