using System.Globalization;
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

        TypeInfo? enumType = null;
        if (ctx.ConstrainedType is { IsGenericParameter: false } constrained && IsEnumType(ref ctx, constrained))
            enumType = constrained;
        if (enumType is null && ctx.Stack.Count >= 1)
        {
            var receiver = ctx.Stack[^1].ExactType;
            if (receiver is not null && IsEnumType(ref ctx, receiver)) enumType = receiver;
        }
        if (enumType is null) return null;
        if (!TryPopArgs(ref ctx, instruction, 1, out var enumArgs)) return false;
        var tag = LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(enumType));
        var map = LiteralArgument(ref ctx, EnumMetadata(ref ctx, enumType));
        AddRuntime(ref ctx, RuntimeOp.EnumToString, [enumArgs[0], tag, map], StackType.Object, call.Signature.ReturnType);
        return true;
    }

    private static bool IsEnumType(ref LowerContext ctx, TypeInfo type) =>
        FrameworkTypeInfo.IsEnum(ctx.Set, ctx.OwnerAssembly, type, ctx.Formatter);

    private static string EnumMetadata(ref LowerContext ctx, TypeInfo type)
    {
        if (!TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, type, out var assembly, out var definition))
            return "flags=0|32|s";
        var metadata = assembly.Metadata;
        var definitionRow = metadata.GetTypeDefinition(definition);
        var flags = AttributeDecoder.Decode(assembly, definitionRow.GetCustomAttributes(), ctx.Formatter,
            "System.FlagsAttribute").Any(static a => a.ArgumentsComplete);
        var storage = TypeFacts.EnumStorage(ctx.Set, type, ctx.Formatter);
        var code = storage == null ? PrimitiveTypeCode.Int32 : TypeShapeInfo.PrimitiveCode(storage);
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
        var header = (flags ? "flags=1|" : "flags=0|") + width.ToString(CultureInfo.InvariantCulture)
            + (NumericConversion.IsUnsigned(code) ? "|u" : "|s");
        return header + string.Concat(entries.OrderBy(e => e.Bits)
            .Select(e => "|" + e.Name + "=" + e.Bits.ToString(CultureInfo.InvariantCulture)));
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
        return IsValueTuple(type) || IsEnumType(ref ctx, type);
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
            int pad = LiteralArgument(ref ctx, null);
            // Create<T1,...,T8> receives T8, whereas the eight-argument
            // constructor already receives a nested ValueTuple as Rest.
            if (factory && count == 8)
            {
                int restTag = LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(tupleType.Args[7]));
                int one = LiteralArgument(ref ctx, 1);
                int rest = ctx.TemporarySlot;
                ctx.Ops.Add(new IrRuntimeCall(rest, StackType.ValueType, RuntimeOp.TupleCreate,
                    [restTag, one, args[7], pad, pad, pad, pad, pad, pad, pad]));
                args[7] = rest;
            }
            AddRuntime(ref ctx, RuntimeOp.TupleCreate,
                [LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(tupleType)), LiteralArgument(ref ctx, count),
                 .. args, .. Enumerable.Repeat(pad, 8 - count)], StackType.ValueType, tupleType);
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
        if (!TryPopArgs(ref ctx, instruction, call.Signature.ParameterTypes.Length + 1, out var operands)) return false;
        var tag = LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(receiver));
        AddRuntime(ref ctx, operation.Value, [.. operands, tag],
            StackTypeOf(call.Signature.ReturnType), call.Signature.ReturnType);
        return true;
    }

    private static bool IsValueTuple(TypeInfo type) =>
        FrameworkTypeInfo.IsValueTuple(type);

    // Called by LowerFieldAccess before framework field rejection. ValueTuple
    // fields live on the runtime tuple object and use explicit slot indices.
    private static bool? LanguageFieldAccess(ref LowerContext ctx, IlInstruction instruction)
    {
        var metadata = ctx.OwnerAssembly.Metadata;
        if (metadata.EntityHandleOrNull(instruction.Operand.Token) is not { Kind: HandleKind.MemberReference } handle)
            return null;
        var member = metadata.GetMemberReference((MemberReferenceHandle)handle);
        var parent = TokenResolver.TypeOf(ctx.OwnerAssembly, member.Parent, ctx.Formatter, ctx.Inst);
        var name = metadata.GetString(member.Name);
        if (!FrameworkTypeInfo.IsValueTuple(ctx.Set, ctx.OwnerAssembly, parent, out var arity))
            return DynamicTarget(ref ctx, instruction, parent, name,
                member.DecodeFieldSignature(ctx.Formatter, new Instantiation(parent.Args, [])));
        // 此协议用 1 到 7 表示 ItemN，8 专用于嵌套的 Rest。解析一次供类型与槽索引共用。
        int index = 8;
        if (name is ['I', 't', 'e', 'm', >= '1' and <= '7']) index = name[^1] - '0';
        else if (name != "Rest") return null;
        if (index > arity) return null;
        // 成员引用也携带签名。拒绝与闭合参数不一致的字段，交给普通字段解析报告诊断。
        TypeInfo fieldType;
        try { fieldType = member.DecodeFieldSignature(ctx.Formatter, new Instantiation(parent.Args, [])); }
        catch (BadImageFormatException) { return null; }
        if (!FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly, fieldType, parent.Args[index - 1])) return null;
        var clone = TypeFacts.IsStructType(ctx.Set, fieldType, ctx.Formatter);
        if (instruction.OpCode.Mnemonic == "ldflda")
        {
            if (!ctx.TryPop(instruction, out var receiver, out _)) return false;
            AddRuntime(ref ctx, RuntimeOp.TupleAddress,
                [receiver, LiteralArgument(ref ctx, index), LiteralArgument(ref ctx, clone ? 1 : 0)],
                StackType.ManagedRef, fieldType);
            return true;
        }
        if (instruction.OpCode.Mnemonic == "ldfld")
        {
            if (!ctx.TryPop(instruction, out var receiver, out _)) return false;
            var indexSlot = LiteralArgument(ref ctx, index);
            var stack = clone ? StackType.ValueType : StackTypeOf(fieldType);
            AddRuntime(ref ctx, RuntimeOp.TupleGet, [receiver, indexSlot], stack, fieldType, cloneReturn: clone);
            return true;
        }
        if (instruction.OpCode.Mnemonic == "stfld")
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
