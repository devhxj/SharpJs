using System.Reflection.Metadata;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    // 仅在未识别时继续匹配。已识别的指令即使弹栈失败也不能再交给另一种协议。
    private static bool? LanguageCall(ref LowerContext ctx, IlInstruction instruction, RawCall call, bool create, bool isVirtual) =>
        TryLowerEnum(ref ctx, instruction, call)
        ?? TryLowerEquality(ref ctx, instruction, call, isVirtual)
        ?? TryLowerGenericMath(ref ctx, instruction, call)
        ?? TryLowerValueTupleCall(ref ctx, instruction, call, create);

    private static bool? TryLowerEnum(ref LowerContext ctx, IlInstruction instruction, RawCall call)
    {
        if (FrameworkTypeInfo.IsCoreIdentity(ctx.Set, ctx.OwnerAssembly, call.Parent, "System.Enum") &&
            call.Name == "HasFlag" &&
            call.Signature.Header.IsInstance && call.Signature.ParameterTypes.Length == 1)
        {
            if (!TryPopArgs(ref ctx, instruction, 2, out var flagArgs)) return false;
            AddRuntime(ref ctx, RuntimeOp.EnumHasFlag, [flagArgs[0], flagArgs[1]], StackType.Int32, call.Signature.ReturnType);
            return true;
        }

        if (call.Name != "ToString" || call.Signature.Header.IsInstance == false ||
            call.Signature.ParameterTypes.Length != 0 ||
            !FrameworkTypeInfo.IsString(ctx.Set, ctx.OwnerAssembly, call.Signature.ReturnType))
            return null;

        // 装箱值走 Object 的正常虚分派。只有尚未装箱的具体枚举需要在此补入常量表。
        var enumType = ctx.ConstrainedType ?? (ctx.Stack is [.., { Type: not StackType.Object } receiver]
            ? receiver.ExactType : null);
        if (enumType == null || ctx.Formatter.EnumDefinition(enumType) is not { } definition) return null;
        if (!ctx.TryPop(instruction, out var slot, out var state)) return false;
        var value = ScalarReceiver(ref ctx, slot, state, definition.Storage);
        var map = LiteralArgument(ref ctx, ctx.Scope.EnumTable(ctx.Formatter, definition, enumType));
        AddRuntime(ref ctx, RuntimeOp.EnumToString, [value, map], StackType.Object, call.Signature.ReturnType);
        return true;
    }

    /// <summary>按底层无符号位模式排序。发射时为每个闭合枚举建立模块内共享的只读表。</summary>
    internal sealed record EnumDescriptor(LoadedAssembly Assembly, TypeDefinitionHandle Definition, string Tag,
        int Width, bool Unsigned, bool Flags, (ulong Bits, string Name)[] Entries);

    private static EnumDescriptor EnumMetadata(TypeNameFormatter formatter,
        (LoadedAssembly Assembly, TypeDefinitionHandle Definition, TypeInfo Storage) type, string tag)
    {
        var (assembly, definition, storage) = type;
        var metadata = assembly.Metadata;
        var definitionRow = metadata.GetTypeDefinition(definition);
        var flags = AttributeDecoder.Decode(assembly, definitionRow.GetCustomAttributes(), formatter,
            "System.FlagsAttribute").Any(static a => a.ArgumentsComplete);
        var code = TypeShapeInfo.PrimitiveCode(storage);
        int width = PrimitiveStorage.FromCode(code).BitWidth;
        if (width == 0) width = sizeof(int) * 8;
        var entries = new List<(ulong Bits, string Name)>();
        foreach (var fieldHandle in definitionRow.GetFields())
        {
            var field = metadata.GetFieldDefinition(fieldHandle);
            if (!field.Attributes.HasFlag(System.Reflection.FieldAttributes.Literal)) continue;
            var constantHandle = field.GetDefaultValue();
            if (constantHandle.IsNil) continue;
            var constant = metadata.GetConstant(constantHandle);
            var reader = metadata.GetBlobReader(constant.Value);
            ulong bits = constant.TypeCode switch
            {
                ConstantTypeCode.Int32 or ConstantTypeCode.UInt32 => reader.ReadUInt32(),
                ConstantTypeCode.Int64 or ConstantTypeCode.UInt64 => reader.ReadUInt64(),
                ConstantTypeCode.Int16 or ConstantTypeCode.UInt16 => reader.ReadUInt16(),
                ConstantTypeCode.Byte or ConstantTypeCode.SByte => reader.ReadByte(),
                _ => throw new BadImageFormatException("Non-integral enum constant")
            };
            entries.Add((bits, metadata.GetString(field.Name)));
        }
        return new(assembly, definition, tag, width, NumericConversion.IsUnsigned(code), flags,
            [.. entries.OrderBy(e => e.Bits)]);
    }

    private static bool? TryLowerEquality(ref LowerContext ctx, IlInstruction instruction, RawCall call, bool isVirtual)
    {
        if (FrameworkTypeInfo.IsEqualityComparer(ctx.Set, ctx.OwnerAssembly, call.Parent))
        {
            var element = call.Parent.Args.Length > 0 ? call.Parent.Args[0] : null;
            var tag = LiteralArgument(ref ctx, element is null || element.IsGenericParameter
                ? "System.Object" : TypeFacts.RuntimeTypeTag(element));
            if (call.Name == "get_Default" && !call.Signature.Header.IsInstance && call.Signature.ParameterTypes.IsEmpty)
            {
                AddRuntime(ref ctx, RuntimeOp.EqualityComparerDefault, [tag], StackType.Object, call.Signature.ReturnType);
                return true;
            }
            if (call.Name == "Equals" && call.Signature.Header.IsInstance && call.Signature.ParameterTypes.Length == 2)
            {
                if (!TryPopArgs(ref ctx, instruction, 3, out var args)) return false;
                AddRuntime(ref ctx, RuntimeOp.EqualityComparerEquals, [.. args, tag],
                    StackType.Int32, call.Signature.ReturnType);
                return true;
            }
            if (call.Name == "GetHashCode" && call.Signature.Header.IsInstance && call.Signature.ParameterTypes.Length == 1)
            {
                if (!TryPopArgs(ref ctx, instruction, 2, out var args)) return false;
                AddRuntime(ref ctx, RuntimeOp.EqualityComparerHash, [.. args, tag], StackType.Int32, call.Signature.ReturnType);
                return true;
            }
        }

        if (call.Name == "Equals" && call.Signature.Header.IsInstance && call.Signature.ParameterTypes.Length == 1 &&
            FrameworkTypeInfo.IsIEquatable(ctx.Set, ctx.OwnerAssembly, call.Parent))
        {
            var receiverType = ReceiverType(ref ctx, isVirtual, call.Signature);
            if (receiverType is null || !IsLanguageEqualityType(ref ctx, receiverType)) return null;
            if (!TryPopArgs(ref ctx, instruction, 2, out var args)) return false;
            var tag = LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(receiverType));
            AddRuntime(ref ctx, RuntimeOp.ValueEquals, [args[0], args[1], tag], StackType.Int32, call.Signature.ReturnType);
            return true;
        }
        return null;
    }

    private static bool IsLanguageEqualityType(ref LowerContext ctx, TypeInfo type)
    {
        if (type.IsGenericParameter) return false;
        if (TypeFacts.IsPrimitiveValueType(type) || FrameworkTypeInfo.IsString(ctx.Set, ctx.OwnerAssembly, type) ||
            FrameworkTypeInfo.IsCoreIdentity(ctx.Set, ctx.OwnerAssembly, type, "System.Decimal")) return true;
        return IsValueTuple(type) || ctx.Formatter.EnumStorage(type) != null;
    }

    private static bool? TryLowerValueTupleCall(ref LowerContext ctx, IlInstruction instruction, RawCall call,
        bool create)
    {
        var receiver = FrameworkTypeInfo.IsObject(ctx.Set, ctx.OwnerAssembly, call.Parent) &&
            ctx.ConstrainedType is { } constrained ? constrained : call.Parent;
        if (!FrameworkTypeInfo.IsValueTuple(ctx.Set, ctx.OwnerAssembly, receiver, out _)) return null;

        bool factory = call.Name == "Create" && !call.Signature.Header.IsInstance;
        if (call.Name == ".ctor" || factory)
        {
            var tupleType = factory ? call.Signature.ReturnType : call.Parent;
            int count = call.Signature.ParameterTypes.Length;
            if (count > 8 || !TryPopArgs(ref ctx, instruction, count, out var args)) return false;
            // Create<T1,...,T8> receives T8, whereas the eight-argument
            // constructor already receives a nested ValueTuple as Rest.
            if (factory && count == 8)
            {
                int restTag = LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(tupleType.Args[7]));
                int mask = LiteralArgument(ref ctx, TypeFacts.TupleCopyMask(ctx.Set, tupleType.Args[7], ctx.Formatter));
                int rest = ctx.TemporarySlot;
                ctx.Ops.Add(new IrRuntimeCall(rest, StackType.ValueType, RuntimeOp.TupleCreate, [restTag, mask, args[7]]));
                args[7] = rest;
            }
            AddRuntime(ref ctx, RuntimeOp.TupleCreate,
                [LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(tupleType)),
                 LiteralArgument(ref ctx, TypeFacts.TupleCopyMask(ctx.Set, tupleType, ctx.Formatter)), .. args],
                StackType.ValueType, tupleType);
            return factory || create || StoreConstructedValue(ref ctx, instruction, tupleType);
        }
        if (create || !call.Signature.Header.IsInstance) return null;
        RuntimeOp? operation = (call.Name, call.Signature.ParameterTypes.Length) switch
        {
            ("Equals", 1) => RuntimeOp.ValueEquals,
            ("GetHashCode", 0) => RuntimeOp.ValueHash,
            ("ToString", 0) => RuntimeOp.ValueToString,
            _ => null
        };
        if (operation is null) return null;
        int arity = ArgumentCount(call.Signature);
        var state = ctx.Stack.Count >= arity ? ctx.Stack[^arity] : default;
        if (!TryPopArgs(ref ctx, instruction, arity, out var operands)) return false;
        operands[0] = ReadReceiver(ref ctx, operands[0], state, StackType.ValueType);
        var tag = LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(receiver));
        AddRuntime(ref ctx, operation.Value, [.. operands, tag],
            StackTypeOf(call.Signature.ReturnType), call.Signature.ReturnType);
        return true;
    }

    private static bool IsValueTuple(TypeInfo type) =>
        FrameworkTypeInfo.IsValueTuple(type);

    // Called by LowerFieldAccess before framework field rejection. ValueTuple
    // fields live on the runtime tuple object and use explicit slot indices.
    private static bool? LanguageFieldAccess(ref LowerContext ctx, IlInstruction instruction, FieldSite field)
    {
        var (parent, name, fieldType, _) = field;
        if (!FrameworkTypeInfo.IsValueTuple(ctx.Set, ctx.OwnerAssembly, parent, out var arity))
            return DynamicTarget(ref ctx, instruction, parent, name, fieldType);

        // 此协议用 1 到 7 表示 ItemN，8 专用于嵌套的 Rest。解析一次供类型与槽索引共用。
        int index = 8;
        if (name is ['I', 't', 'e', 'm', >= '1' and <= '7']) index = name[^1] - '0';
        else if (name != "Rest") return null;
        if (index > arity) return null;
        // 成员引用也携带签名。拒绝与闭合参数不一致的字段，交给普通字段解析报告诊断。
        if (!FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly, fieldType, parent.Args[index - 1])) return null;
        var clone = TypeFacts.NeedsValueCopy(ctx.Set, fieldType, ctx.Formatter);
        if (instruction.OpCode == ILOpCode.Ldflda)
        {
            if (!ctx.TryPop(instruction, out var receiver, out _)) return false;
            AddRuntime(ref ctx, RuntimeOp.TupleAddress,
                [receiver, LiteralArgument(ref ctx, index), LiteralArgument(ref ctx, clone ? 1 : 0)],
                StackType.ManagedRef, fieldType, valueStorage: ValueStorage(ref ctx, fieldType, clone));
            return true;
        }
        if (instruction.OpCode == ILOpCode.Ldfld)
        {
            if (!ctx.TryPop(instruction, out var receiver, out _)) return false;
            var indexSlot = LiteralArgument(ref ctx, index);
            var stack = clone ? StackType.ValueType : StackTypeOf(fieldType);
            AddRuntime(ref ctx, RuntimeOp.TupleGet, [receiver, indexSlot], stack, fieldType, cloneReturn: clone);
            return true;
        }
        if (instruction.OpCode == ILOpCode.Stfld)
        {
            if (!TryPopArgs(ref ctx, instruction, 2, out var args)) return false;
            var indexSlot = LiteralArgument(ref ctx, index);
            var cloneSlot = LiteralArgument(ref ctx, clone ? 1 : 0);
            AddRuntime(ref ctx, RuntimeOp.TupleSet, [args[0], indexSlot, args[1], cloneSlot], null);
            return true;
        }
        return null;
    }
}
