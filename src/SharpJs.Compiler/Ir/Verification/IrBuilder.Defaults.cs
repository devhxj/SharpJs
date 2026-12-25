using FieldAttributes = System.Reflection.FieldAttributes;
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
    private static bool LowerInitObj(ref LowerContext ctx, IlInstruction insn)
    {
        var typeInfo = OperandType(ref ctx, insn);
        if (ctx.Stack.Count == 0) return ctx.TryPop(insn, out _, out _);
        var targetSlot = ctx.Stack.Count - 1;
        var targetState = ctx.Stack[targetSlot];
        if (ctx.Bindings.TryGetDefaultValue(typeInfo.Display, out var factory))
            return LowerBoundInitialization(ref ctx, insn, factory, [], typeInfo);
        if (NullableTypeInfo.IsNullable(typeInfo) || TypeFacts.IsPrimitiveValueType(typeInfo) || BindingTable.IsRuntimeProjection(typeInfo.Display) ||
            TypeFacts.EnumStorage(ctx.Set, typeInfo, ctx.Formatter) != null || IsValueTuple(typeInfo) ||
            TypeFacts.IsInlineArray(ctx.Set, typeInfo, ctx.Formatter))
        {
            return PushDefault(ref ctx, insn, typeInfo) && StoreConstructedValue(ref ctx, insn, typeInfo);
        }
        ctx.Stack.RemoveAt(targetSlot);
        if (!TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, typeInfo, out var asm, out var def))
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} initobj 未解析类型：{typeInfo.Display}。");
        ctx.Ops.Add(new IrInitObj(targetSlot, TypePlan.InternalTypeJsName(asm, def, typeInfo.Args), !targetState.IsDirectRef));
        return true;
    }

    private static bool PushDefault(ref LowerContext ctx, IlInstruction insn, TypeInfo type)
    {
        if (ctx.Bindings.TryGetDefaultValue(type.Display, out var factory))
            return LowerBindingCall(ref ctx, insn, factory, factory.FullSignature, [], type, isConstructor: true);
        if (IsValueTuple(type))
        {
            var operands = new int[10];
            operands[0] = LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(type));
            operands[1] = LiteralArgument(ref ctx, type.Args.Length);
            int pad = LiteralArgument(ref ctx, null);
            for (int i = 0; i < 8; i++)
            {
                if (i >= type.Args.Length) operands[i + 2] = pad;
                else if (!PushDefault(ref ctx, insn, type.Args[i]) ||
                    !ctx.TryPop(insn, out operands[i + 2], out _)) return false;
                else if (i + 1 < type.Args.Length)
                {
                    // Preserve this value while the next default reuses its stack slot.
                    int temp = ctx.TemporarySlot;
                    ctx.Ops.Add(new IrCopy(temp, StorageStack(ctx.Set, ctx.Formatter, type.Args[i]), operands[i + 2]));
                    operands[i + 2] = temp;
                }
            }
            AddRuntime(ref ctx, RuntimeOp.TupleCreate, operands, StackType.ValueType, type);
            return true;
        }
        if (TypeFacts.EnumStorage(ctx.Set, type, ctx.Formatter) is { } underlying)
            return PushDefault(ref ctx, insn, underlying);
        if (WhiteList.Runtime.Defaults.TryGetValue(type.DefinitionName, out var runtime))
        {
            ImmutableArray<int> arguments = [];
            if (runtime.ArgumentIndex >= 0)
            {
                if (runtime.ArgumentIndex >= type.Args.Length)
                    return ctx.Error(DiagnosticIds.UnmappedApi, $"默认值工厂缺少类型参数：{type.Display}。");
                if (!PushDefault(ref ctx, insn, type.Args[runtime.ArgumentIndex]) ||
                    !ctx.TryPop(insn, out var argument, out _)) return false;
                arguments = [argument];
            }
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object), StackType.Object, runtime.Operation, arguments));
        }
        else if (TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, type, out var inlineAssembly, out var inlineDefinition) &&
                 TypeShape.TryGetInlineArrayLength(inlineAssembly, inlineDefinition, ctx.Formatter, out var inlineLength))
            return PushInlineArrayDefault(ref ctx, insn, type, inlineLength, inlineAssembly, inlineDefinition);
        else if (WhiteList.FrameworkInlineArrays.TryGetValue(type.DefinitionName, out var frameworkInlineLength))
            return PushInlineArrayDefault(ref ctx, insn, type, frameworkInlineLength, null, default);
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

    // 元数据和框架清单只决定长度来源。两者都要在递归构造元素期间保留长度和复制标记，
    // 否则嵌套数组的默认值会覆盖外层操作数。
    private static bool PushInlineArrayDefault(ref LowerContext ctx, IlInstruction insn, TypeInfo type,
        int length, LoadedAssembly? assembly, TypeDefinitionHandle definition)
    {
        var lengthSlot = ctx.Push(StackType.Int32);
        ctx.Ops.Add(new IrLoadConst(lengthSlot, StackType.Int32, length));
        var elementType = !type.Args.IsDefaultOrEmpty ? type.Args[0] :
            assembly is null ? FrameworkInlineArrayElementType(ctx.Set, ctx.OwnerAssembly, type, ctx.Formatter) :
            InlineArrayElementType(assembly, definition, type, ctx.Formatter);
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

    private static TypeInfo? InlineArrayElementType(LoadedAssembly assembly, TypeDefinitionHandle definition,
        TypeInfo type, TypeNameFormatter formatter)
    {
        var reader = assembly.Metadata;
        var instantiation = type.Args.IsDefaultOrEmpty
            ? Instantiation.Empty
            : new Instantiation(type.Args, ImmutableArray<TypeInfo>.Empty);
        foreach (var fieldHandle in reader.GetTypeDefinition(definition).GetFields())
        {
            var field = reader.GetFieldDefinition(fieldHandle);
            if (field.Attributes.HasFlag(FieldAttributes.Static)) continue;
            return field.DecodeSignature(formatter, instantiation);
        }
        return null;
    }

    private static TypeInfo? FrameworkInlineArrayElementType(AssemblySet set, LoadedAssembly owner,
        TypeInfo type, TypeNameFormatter formatter)
    {
        if (!TypeFacts.TryResolve(set, owner, type, out var assembly, out var definition)) return null;
        return InlineArrayElementType(assembly, definition, type, formatter);
    }
}
