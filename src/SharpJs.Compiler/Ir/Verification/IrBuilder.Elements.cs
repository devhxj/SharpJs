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
    // ldind/ldelem 的短形式把元素类型编码在操作码中。按 ILOpCode 取元素类型，
    // 再从同一 PrimitiveStorage 推导栈类别、宽度和浮点归一化。
    private static bool LowerIndirectLoad(ref LowerContext ctx, IlInstruction insn)
    {
        var refSlot = ctx.Pop(out var pointer);
        // 闭合后的 ldobj/stobj 与短形式共享同一地址判定。泛型 T* 是字节地址，没有 ref.get/set。
        var type = insn.HasToken ? OperandType(ref ctx, insn) : null;
        var clone = type != null && TypeFacts.NeedsValueCopy(ctx.Set, type, ctx.Formatter);
        var element = type == null ? MemoryAccess.ElementType(insn.OpCode) : ctx.Formatter.EnumStorage(type) ?? type;
        var storage = PrimitiveStorage.FromType(element);
        var st = StorageStack(ctx.Formatter, element, clone);
        var slot = ctx.Push(st, storage.IsFloat32, clone, exactType: type);
        if (pointer.Type == StackType.NativeInt)
            return NativeAccess(ref ctx, element, slot, st, [refSlot]);
        ctx.Ops.Add(new IrLoadIndirect(slot, st, refSlot, clone));
        return true;
    }

    private static bool LowerIndirectStore(ref LowerContext ctx, IlInstruction insn)
    {
        var valSlot = ctx.Pop();
        var refSlot = ctx.Pop(out var reference);
        var type = insn.HasToken ? OperandType(ref ctx, insn) : null;
        var clone = type != null && TypeFacts.NeedsValueCopy(ctx.Set, type, ctx.Formatter);
        var element = type == null ? MemoryAccess.ElementType(insn.OpCode, reference.ExactType) : ctx.Formatter.EnumStorage(type) ?? type;
        if (reference.Type == StackType.NativeInt)
            return NativeAccess(ref ctx, element, null, null, [refSlot, valSlot]);
        ctx.Ops.Add(new IrStoreIndirect(refSlot, valSlot, clone, MarshallingTable.For(element)));
        return true;
    }

    /// <summary>原生地址是字节偏移。多字段值按与 Unsafe 和 Span 相同的布局读写，不能将偏移当成托管引用。</summary>
    private static bool NativeAccess(ref LowerContext ctx, TypeInfo element, int? slot, StackType? result, ImmutableArray<int> args,
        int? fieldOffset = null)
    {
        if (PrimitiveStorage.FromType(element).IsPrimitive)
            ctx.Ops.Add(new IrRuntimeCall(slot, result, result switch
                {
                    null => RuntimeOp.MemoryStore, StackType.ManagedRef => RuntimeOp.MemoryReference, _ => RuntimeOp.MemoryLoad
                }, args) { ElementTag = TypeFacts.RuntimeTypeTag(element), NativeFieldOffset = fieldOffset });
        else if (ctx.Session.Storage(element) is { } layout)
            ctx.Ops.Add(new IrRuntimeCall(slot, result, result switch
                {
                    null => RuntimeOp.MemoryStructStore, StackType.ManagedRef => RuntimeOp.MemoryStructReference, _ => RuntimeOp.MemoryStructLoad
                }, args) { Storage = layout, NativeFieldOffset = fieldOffset });
        else return ctx.Error(DiagnosticIds.UnsupportedIL, $"无法按原生地址读写 {element.Display} 的存储布局。");
        return true;
    }

    private static bool NativeFieldAccess(ref LowerContext ctx, ILOpCode op, TypeInfo type, int offset)
    {
        var element = ctx.Formatter.EnumStorage(type) ?? type;
        if (op == ILOpCode.Stfld)
        {
            var value = ctx.Pop();
            var pointer = ctx.Pop();
            return NativeAccess(ref ctx, element, null, null, [pointer, value], offset);
        }
        var receiver = ctx.Pop();
        var clone = TypeFacts.NeedsValueCopy(ctx.Set, type, ctx.Formatter);
        var result = op == ILOpCode.Ldflda ? StackType.ManagedRef : StorageStack(ctx.Formatter, element, clone);
        var slot = ctx.Push(result, PrimitiveStorage.FromType(element).IsFloat32, clone, exactType: type);
        return NativeAccess(ref ctx, element, slot, result, [receiver], offset);
    }

    private static bool LowerArrayLoad(ref LowerContext ctx, IlInstruction insn) =>
        LowerArrayLoad(ref ctx, insn, insn.HasToken ? OperandType(ref ctx, insn) : null);

    private static bool LowerArrayLoad(ref LowerContext ctx, IlInstruction insn, TypeInfo? type)
    {
        // 带类型令牌的 ldelem 保留精确类型。短形式只给出栈类别及读取时的强制转换。
        var index = ctx.Pop();
        var array = ctx.Pop();
        var clone = type is not null && TypeFacts.NeedsValueCopy(ctx.Set, type, ctx.Formatter);
        var element = type == null ? MemoryAccess.ElementType(insn.OpCode) : ctx.Formatter.EnumStorage(type) ?? type;
        var storage = PrimitiveStorage.FromType(element);
        var stack = StorageStack(ctx.Formatter, element, clone);
        var slot = ctx.Push(stack, storage.IsFloat32, clone, exactType: type);
        ctx.Ops.Add(new IrLoadElem(slot, stack, array, index, clone, storage.LoadCoercion));
        return true;
    }

    private static bool LowerArrayStore(ref LowerContext ctx, IlInstruction insn) =>
        LowerArrayStore(ref ctx, insn, insn.HasToken ? OperandType(ref ctx, insn) : null);

    private static bool LowerArrayStore(ref LowerContext ctx, IlInstruction insn, TypeInfo? type)
    {
        var value = ctx.Pop(out var operand);
        var index = ctx.Pop();
        var array = ctx.Pop(out var state);
        var clone = type is not null && TypeFacts.NeedsValueCopy(ctx.Set, type, ctx.Formatter);
        var marshal = type == null ? MarshallingTable.For(MemoryAccess.ElementType(insn.OpCode, state.ExactType))
            : MarshallingTable.Storage(type, ctx.Formatter);
        ctx.Ops.Add(new IrStoreElem(array, index, value, clone, marshal)
            { ValueType = operand.Type == StackType.Object ? operand.ExactType : null });
        return true;
    }

    private static bool LowerArrayAddress(ref LowerContext ctx, IlInstruction insn)
    {
        var typeInfo = OperandType(ref ctx, insn);
        var idxSlot = ctx.Pop();
        var arrSlot = ctx.Pop();
        var isStruct = TypeFacts.NeedsValueCopy(ctx.Set, typeInfo, ctx.Formatter);
        ctx.Ops.Add(new IrArrayElemRef(ctx.Push(StackType.ManagedRef, exactType: typeInfo), arrSlot, idxSlot, isStruct)
        {
            ValueStorage = ValueStorage(ref ctx, typeInfo, isStruct),
            LoadCoercion = PrimitiveStorage.FromType(ctx.Formatter.EnumStorage(typeInfo) ?? typeInfo).LoadCoercion,
            ExpectedElementType = WritableElementType(ref ctx, typeInfo)
        });
        return true;
    }

    private static bool LowerNewArr(ref LowerContext ctx, IlInstruction insn) =>
        LowerNewArr(ref ctx, insn, OperandType(ref ctx, insn));

    private static bool LowerNewArr(ref LowerContext ctx, IlInstruction insn, TypeInfo elemType)
    {
        var arrTypeInfo = ctx.Formatter.GetSZArrayType(elemType);
        var lenSlot = ctx.Pop();
        return AllocateArray(ref ctx, insn, arrTypeInfo, elemType, [lenSlot]);
    }

    private static TypeInfo? WritableElementType(ref LowerContext ctx, TypeInfo element) =>
        TypeFacts.IsValueType(ctx.Set, element, ctx.Formatter) ? null : element;

    /// <summary>ILSpy 把向量和矩形数组的分配都还原为 NewArr。两种形状使用同一元素表示和初始化协议。</summary>
    private static bool AllocateArray(ref LowerContext ctx, IlInstruction insn, TypeInfo array, TypeInfo elemType,
        ImmutableArray<int> dimensions)
    {
        if (!TryArrayLayout(ref ctx, insn, elemType, out var layout)) return false;
        ctx.Ops.Add(new IrNewArray(ctx.Push(StackType.Object, exactType: array), dimensions, layout));
        return true;
    }

    /// <summary>先解析闭合元素的存储与装箱规则。数组工厂只有在查询求出长度之后才执行分配。</summary>
    private static bool TryArrayLayout(ref LowerContext ctx, IlInstruction insn, TypeInfo elemType,
        out IrArrayLayout layout)
    {
        if (ArrayLayout(ctx.Boundaries, elemType, out var error) is { } resolved)
        {
            layout = resolved;
            return true;
        }
        layout = null!;
        return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} {error}");
    }

    /// <summary>每层向量独立拥有元素类型及协变规则。元素无需转换时仍要给子向量登记布局。</summary>
    private static MarshalSpec? InboundArray(BoundaryContext ctx, TypeInfo element, MarshalSpec spec, out string? error)
    {
        if (ArrayLayout(ctx, element, out error) is not { } layout) return null;
        if (TypeShapeInfo.IsSZArray(element, out var child))
        {
            var item = spec.ArrayElement ?? MarshallingTable.Storage(element, ctx.Formatter);
            if (InboundArray(ctx, child, item, out error) is not { } nested) return null;
            layout = layout with { Nested = nested };
        }
        return spec with { InboundArray = layout };
    }

    /// <summary>数组声明的语义与长度、分配站点无关。入口传入的 JS 数组也按这份布局登记。</summary>
    private static IrArrayLayout? ArrayLayout(BoundaryContext ctx, TypeInfo elemType, out string? error)
    {
        error = null;
        // 枚举数组仍以枚举标识运行时类型，元素存储遵守其整数宽度。引用数组检查不适用于枚举。
        var storage = PrimitiveStorage.FromType(ctx.Formatter.EnumStorage(elemType) ?? elemType);
        var typedCtor = storage.TypedArray;
        TypeInfo? initial = null;
        if (typedCtor == null && elemType.IsNamed)
        {
            var plan = DefaultValuePlan.Resolve(ctx.Set, ctx.Formatter, ctx.Bindings, elemType);
            if ((error = plan.Error) != null) return null;
            if (plan.RequiresConstruction || NullableTypeInfo.IsNullable(elemType))
                initial = elemType;
        }

        NativeArrayElement? native = null;
        bool reference = TypeShapeInfo.PrimitiveCode(elemType) is PrimitiveTypeCode.Object or PrimitiveTypeCode.String;
        if (typedCtor == null && initial == null && elemType.IsNamed &&
            TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, elemType, out var owner, out var definition))
        {
            if (WebProjection.Host(owner, definition) is { } host)
                native = new(host.Path(ctx.Formatter),
                    TypeFacts.IsValueTypeDefinition(ctx.Set, owner, definition, ctx.Formatter));
            else if (ctx.Session.Shapes.Resolve(owner, definition, ctx.Formatter) != null)
                native = new(null, false);
            else reference = !TypeFacts.IsValueTypeDefinition(ctx.Set, owner, definition, ctx.Formatter);
        }
        return new IrArrayLayout(elemType, initial)
        {
            Storage = storage,
            HasReferenceElements = reference,
            NativeElement = native,
            ElementBox = NullableTypeInfo.IsNullable(elemType) || ctx.Formatter.EnumDefinition(elemType) != null
                ? ElementBox(ctx.Set, ctx.Formatter, ctx.Scope, elemType) : null
        };
    }
}
