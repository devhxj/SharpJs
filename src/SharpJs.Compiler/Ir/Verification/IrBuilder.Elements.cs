using System.Reflection.Metadata;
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
        if (!ctx.TryPop(insn, out var refSlot, out var pointer)) return false;
        var element = MemoryAccess.ElementType(insn.OpCode);
        var storage = PrimitiveStorage.FromType(element);
        var st = StackTypeOf(element);
        if (pointer.Type == StackType.NativeInt && storage.IsPrimitive)
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(st, storage.IsFloat32), st, RuntimeOp.MemoryLoad, [refSlot])
                { ElementTag = TypeFacts.RuntimeTypeTag(element) });
        else ctx.Ops.Add(new IrLoadIndirect(ctx.Push(st, storage.IsFloat32), st, refSlot, NeedsClone: false));
        return true;
    }

    private static bool LowerIndirectStore(ref LowerContext ctx, IlInstruction insn)
    {
        if (!ctx.TryPop(insn, out var valSlot, out _) || !ctx.TryPop(insn, out var refSlot, out var reference)) return false;
        var element = MemoryAccess.ElementType(insn.OpCode, reference.ExactType);
        var storage = PrimitiveStorage.FromType(element);
        if (reference.Type == StackType.NativeInt && storage.IsPrimitive)
            ctx.Ops.Add(new IrRuntimeCall(null, null, RuntimeOp.MemoryStore, [refSlot, valSlot])
                { ElementTag = TypeFacts.RuntimeTypeTag(element) });
        else ctx.Ops.Add(new IrStoreIndirect(refSlot, valSlot, NeedsClone: false, MarshallingTable.For(element)));
        return true;
    }

    private static bool LowerLoadObject(ref LowerContext ctx, IlInstruction insn)
    {
        var typeInfo = OperandType(ref ctx, insn);
        if (!ctx.TryPop(insn, out var refSlot, out var refState)) return false;
        var isStruct = TypeFacts.IsStructType(ctx.Set, typeInfo, ctx.Formatter);
        var storage = PrimitiveStorage.FromType(typeInfo);
        var st = isStruct ? StackType.ValueType : StorageStack(ctx.Formatter, typeInfo);
        var resultSlot = ctx.Push(st, storage.IsFloat32, isStruct, exactType: typeInfo);
        if (refState.IsDirectRef)
            ctx.Ops.Add(new IrCopy(resultSlot, st, refSlot));
        else
            ctx.Ops.Add(new IrLoadIndirect(resultSlot, st, refSlot, isStruct));
        return true;
    }

    private static bool LowerStoreObject(ref LowerContext ctx, IlInstruction insn)
    {
        var typeInfo = OperandType(ref ctx, insn);
        if (!ctx.TryPop(insn, out var valSlot, out _) || !ctx.TryPop(insn, out var refSlot, out _)) return false;
        var isStruct = TypeFacts.IsStructType(ctx.Set, typeInfo, ctx.Formatter);
        ctx.Ops.Add(new IrStoreIndirect(refSlot, valSlot, isStruct, MarshallingTable.For(typeInfo)));
        return true;
    }

    private static bool LowerArrayLoad(ref LowerContext ctx, IlInstruction insn)
    {
        // 带类型令牌的 ldelem 保留精确类型。短形式只给出栈类别及读取时的强制转换。
        var type = insn.HasToken ? OperandType(ref ctx, insn) : null;
        if (!ctx.TryPop(insn, out var index, out _) || !ctx.TryPop(insn, out var array, out _)) return false;
        var clone = type is not null && TypeFacts.IsStructType(ctx.Set, type, ctx.Formatter);
        var element = type ?? MemoryAccess.ElementType(insn.OpCode);
        var storage = PrimitiveStorage.FromType(element);
        var stack = type is null ? StackTypeOf(element) :
            clone ? StackType.ValueType : StorageStack(ctx.Formatter, type);
        var slot = ctx.Push(stack, storage.IsFloat32, clone, exactType: type);
        ctx.Ops.Add(new IrLoadElem(slot, stack, array, index, clone, storage.LoadCoercion));
        return true;
    }

    private static bool LowerArrayStore(ref LowerContext ctx, IlInstruction insn)
    {
        var type = insn.HasToken ? OperandType(ref ctx, insn) : null;
        if (!ctx.TryPop(insn, out var value, out _) || !ctx.TryPop(insn, out var index, out _) ||
            !ctx.TryPop(insn, out var array, out var state)) return false;
        var clone = type is not null && TypeFacts.IsStructType(ctx.Set, type, ctx.Formatter);
        var marshal = MarshallingTable.For(type ?? MemoryAccess.ElementType(insn.OpCode, state.ExactType));
        ctx.Ops.Add(new IrStoreElem(array, index, value, clone, marshal));
        return true;
    }

    private static bool LowerArrayAddress(ref LowerContext ctx, IlInstruction insn)
    {
        var typeInfo = OperandType(ref ctx, insn);
        if (!ctx.TryPop(insn, out var idxSlot, out _) || !ctx.TryPop(insn, out var arrSlot, out _)) return false;
        var isStruct = TypeFacts.IsStructType(ctx.Set, typeInfo, ctx.Formatter);
        ctx.Ops.Add(new IrArrayElemRef(ctx.Push(StackType.ManagedRef, exactType: typeInfo), arrSlot, idxSlot, isStruct)
        {
            ExpectedElementType = TypeFacts.IsValueType(ctx.Set, typeInfo, ctx.Formatter)
                ? null : TypeFacts.RuntimeTypeTag(typeInfo)
        });
        return true;
    }

    private static bool LowerNewArr(ref LowerContext ctx, IlInstruction insn)
    {
        var elemType = OperandType(ref ctx, insn);
        var arrTypeInfo = new TypeInfo(elemType.Display + "[]", TypeSource.Other, null, null, [elemType]);
        if (IsValueTuple(elemType))
        {
            // Keep the length live while constructing the default tuple.
            if (!PushDefault(ref ctx, insn, elemType) || !TryPopArgs(ref ctx, insn, 2, out var args)) return false;
            AddRuntime(ref ctx, RuntimeOp.TupleArray, args, StackType.Object, arrTypeInfo);
            return true;
        }
        if (!ctx.TryPop(insn, out var lenSlot, out _)) return false;
        var elemTag = TypeFacts.RuntimeTypeTag(elemType);
        // 枚举数组仍以枚举标识运行时类型，元素存储遵守其整数宽度。引用数组检查不适用于枚举。
        var typedCtor = PrimitiveStorage.FromType(ctx.Formatter.EnumStorage(elemType) ?? elemType).TypedArray;
        var isStruct = typedCtor is null && TypeFacts.IsStructType(ctx.Set, elemType, ctx.Formatter);
        string? structTypeJs = null;
        if (isStruct)
        {
            if (!TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, elemType, out var sAsm, out var sDef))
                return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} newarr 未解析值类型：{elemType.Display}。");
            structTypeJs = TypePlan.InternalTypeJsName(sAsm, sDef, elemType.Args);
        }

        NativeArrayElement? native = null;
        if (typedCtor == null && !isStruct && elemType.IsNamed &&
            TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, elemType, out var owner, out var definition))
        {
            if (WebProjection.IsHost(owner, definition))
                native = new(HostNames.Path(owner, definition, ctx.Formatter),
                    TypeFacts.IsValueTypeDefinition(ctx.Set, owner, definition, ctx.Formatter));
            else if (ctx.Session.Records.Resolve(owner, definition, ctx.Formatter) != null)
                native = new(null, false);
        }
        ctx.Ops.Add(new IrNewArray(ctx.Push(StackType.Object, exactType: arrTypeInfo), lenSlot, typedCtor, elemTag, structTypeJs)
            {
                NullableElements = NullableTypeInfo.IsNullable(elemType),
                NativeElement = native,
                CovariantTags = typedCtor == null && !isStruct ? CovariantArrayTags(ref ctx, elemType) : []
            });
        return true;
    }
}
