using System.Collections.Immutable;
using System.Globalization;
using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private readonly record struct RawCall(
        TypeInfo Parent,
        string Name,
        MethodSignature<TypeInfo> Signature,
        ImmutableArray<TypeInfo> MethodArgs,
        string FullSignature);

    // ValueTuple, record equality, EqualityComparer<T>.Default, IEquatable<T>,
    // generic math and enum helpers all need a small
    // amount of metadata-driven lowering before the generic framework dispatch
    // path rejects the framework member.
    private static bool? LanguageCall(ref LowerContext ctx, IlInstruction instruction, bool create)
    {
        if (!TryReadRawCall(ref ctx, instruction, out var call)) return null;
        if (HasBinding(ref ctx, call)) return null;

        if (TryLowerEnum(ref ctx, instruction, call, out var enumResult)) return enumResult;
        if (TryLowerEquality(ref ctx, instruction, call, out var equality)) return equality;
        if (TryLowerGenericMath(ref ctx, instruction, call, out var math)) return math;
        if (TryLowerValueTupleCall(ref ctx, instruction, call, create, out var tuple)) return tuple;
        return null;
    }

    private static bool HasBinding(ref LowerContext ctx, RawCall call) =>
        ctx.Bindings.TryGetCall(call.FullSignature, call.Signature, call.Name, null, out _, out _);

    private static bool TryReadRawCall(ref LowerContext ctx, IlInstruction instruction, out RawCall call)
    {
        call = default;
        var metadata = ctx.OwnerAssembly.Metadata;
        if (metadata.EntityHandleOrNull(instruction.Operand.Token) is not { } handle) return false;
        var methodArgs = ImmutableArray<TypeInfo>.Empty;
        if (handle.Kind == HandleKind.MethodSpecification)
        {
            var specification = metadata.GetMethodSpecification((MethodSpecificationHandle)handle);
            methodArgs = specification.DecodeSignature(ctx.Formatter, ctx.Inst);
            handle = specification.Method;
        }
        if (handle.Kind != HandleKind.MemberReference) return false;
        var member = metadata.GetMemberReference((MemberReferenceHandle)handle);
        var parent = TokenResolver.TypeOf(ctx.OwnerAssembly, member.Parent, ctx.Formatter, ctx.Inst);
        var name = metadata.GetString(member.Name);
        var signature = member.DecodeMethodSignature(ctx.Formatter, new Instantiation(parent.Args, methodArgs));
        var full = Naming.MethodSignatureText(signature, parent.Display + "::" + name);
        call = new RawCall(parent, name, signature, methodArgs, full);
        return true;
    }

    private static bool TryPopArgs(ref LowerContext ctx, IlInstruction instruction, int count, out int[] slots)
    {
        slots = new int[count];
        for (var i = count - 1; i >= 0; i--)
            if (!ctx.TryPop(instruction, out slots[i], out _)) return false;
        return true;
    }

    private static void AddRuntime(ref LowerContext ctx, RuntimeOp operation, int[] arguments,
        StackType? resultType, TypeInfo? exactType = null, bool cloneReturn = false)
    {
        int? result = resultType.HasValue
            ? ctx.Push(resultType.Value, exactType?.Display == "float32", resultType == StackType.ValueType, exactType: exactType)
            : null;
        ctx.Ops.Add(new IrRuntimeCall(result, resultType, operation, [.. arguments], CloneReturn: cloneReturn));
    }


    private static bool TryLowerEnum(ref LowerContext ctx, IlInstruction instruction, RawCall call, out bool handled)
    {
        handled = false;
        if (call.Parent.DefinitionName == "System.Enum" && call.Name == "HasFlag" &&
            call.Signature.Header.IsInstance && call.Signature.ParameterTypes.Length == 1)
        {
            if (!TryPopArgs(ref ctx, instruction, 2, out var flagArgs)) { handled = false; return true; }
            AddRuntime(ref ctx, RuntimeOp.EnumHasFlag, [flagArgs[0], flagArgs[1]], StackType.Int32, call.Signature.ReturnType);
            handled = true;
            return true;
        }

        if (call.Name != "ToString" || call.Signature.Header.IsInstance == false ||
            call.Signature.ParameterTypes.Length != 0 || call.Signature.ReturnType.Display != "string")
            return false;

        TypeInfo? enumType = null;
        if (ctx.ConstrainedType is { IsGenericParameter: false } constrained && IsEnumType(ref ctx, constrained))
            enumType = constrained;
        if (enumType is null && ctx.Stack.Count >= 1)
        {
            var receiver = ctx.Stack[^1].ExactType;
            if (receiver is not null && IsEnumType(ref ctx, receiver)) enumType = receiver;
        }
        if (enumType is null) return false;
        if (!TryPopArgs(ref ctx, instruction, 1, out var enumArgs)) { handled = false; return true; }
        var tag = LiteralArgument(ref ctx, TypePlan.RuntimeTypeTag(enumType));
        var map = LiteralArgument(ref ctx, EnumMetadata(ref ctx, enumType));
        AddRuntime(ref ctx, RuntimeOp.EnumToString, [enumArgs[0], tag, map], StackType.Object, call.Signature.ReturnType);
        handled = true;
        return true;
    }

    private static bool IsEnumType(ref LowerContext ctx, TypeInfo type) =>
        type.DefinitionName == "System.Enum" || TypePlan.EnumStorage(ctx.Set, type, ctx.Formatter) != null;

    private static string EnumMetadata(ref LowerContext ctx, TypeInfo type)
    {
        if (!TypePlan.TryResolve(ctx.Set, ctx.OwnerAssembly, type, out var assembly, out var definition))
            return "flags=0|32|s";
        var metadata = assembly.Metadata;
        var definitionRow = metadata.GetTypeDefinition(definition);
        var flags = AttributeDecoder.Decode(assembly, definitionRow.GetCustomAttributes(), ctx.Formatter,
            "System.FlagsAttribute").Any(static a => a.ArgumentsComplete);
        var storage = TypePlan.EnumStorage(ctx.Set, type, ctx.Formatter);
        var name = storage == null ? "int32" : TypeNameFormatter.SignatureName(storage.Display);
        int width = name switch { "int8" or "uint8" => 8, "int16" or "uint16" => 16, "int64" or "uint64" => 64, _ => 32 };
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
            + (UnsignedNumeric(name) ? "|u" : "|s");
        return header + string.Concat(entries.OrderBy(e => e.Bits)
            .Select(e => "|" + e.Name + "=" + e.Bits.ToString(CultureInfo.InvariantCulture)));
    }

    private static bool TryLowerEquality(ref LowerContext ctx, IlInstruction instruction, RawCall call, out bool handled)
    {
        handled = false;
        if (call.Parent.DefinitionName == "System.Collections.Generic.EqualityComparer`1" ||
            call.Parent.Display.StartsWith("System.Collections.Generic.EqualityComparer<", StringComparison.Ordinal))
        {
            var element = call.Parent.Args.Length > 0 ? call.Parent.Args[0] : null;
            var tag = LiteralArgument(ref ctx, element is null || element.IsGenericParameter
                ? "System.Object" : TypePlan.RuntimeTypeTag(element));
            if (call.Name == "get_Default" && !call.Signature.Header.IsInstance && call.Signature.ParameterTypes.IsEmpty)
            {
                AddRuntime(ref ctx, RuntimeOp.EqualityComparerDefault, [tag], StackType.Object, call.Signature.ReturnType);
                handled = true;
                return true;
            }
            if (call.Name == "Equals" && call.Signature.Header.IsInstance && call.Signature.ParameterTypes.Length == 2)
            {
                if (!TryPopArgs(ref ctx, instruction, 3, out var args)) { handled = false; return true; }
                AddRuntime(ref ctx, RuntimeOp.EqualityComparerEquals, [.. args, tag],
                    StackType.Int32, call.Signature.ReturnType);
                handled = true;
                return true;
            }
            if (call.Name == "GetHashCode" && call.Signature.Header.IsInstance && call.Signature.ParameterTypes.Length == 1)
            {
                if (!TryPopArgs(ref ctx, instruction, 2, out var args)) { handled = false; return true; }
                AddRuntime(ref ctx, RuntimeOp.EqualityComparerHash, [.. args, tag], StackType.Int32, call.Signature.ReturnType);
                handled = true;
                return true;
            }
        }

        if (call.Name == "Equals" && call.Signature.Header.IsInstance && call.Signature.ParameterTypes.Length == 1 &&
            (call.Parent.DefinitionName == "System.IEquatable`1" ||
             call.Parent.Display.StartsWith("System.IEquatable<", StringComparison.Ordinal)))
        {
            var receiverType = ReceiverType(ref ctx, instruction.OpCode.Mnemonic == "callvirt", call.Signature);
            if (receiverType is null || !IsLanguageEqualityType(ref ctx, receiverType)) return false;
            if (!TryPopArgs(ref ctx, instruction, 2, out var args)) { handled = false; return true; }
            var tag = LiteralArgument(ref ctx, TypePlan.RuntimeTypeTag(receiverType));
            AddRuntime(ref ctx, RuntimeOp.ValueEquals, [args[0], args[1], tag], StackType.Int32, call.Signature.ReturnType);
            handled = true;
            return true;
        }
        return false;
    }

    private static bool IsLanguageEqualityType(ref LowerContext ctx, TypeInfo type)
    {
        if (type.IsGenericParameter) return false;
        if (TypePlan.IsPrimitiveValueType(type) || type.Display is "string" or "System.String" or "System.Decimal") return true;
        return IsValueTuple(type) || IsEnumType(ref ctx, type);
    }

    private static bool TryLowerGenericMath(ref LowerContext ctx, IlInstruction instruction, RawCall call, out bool handled)
    {
        handled = false;
        if (!call.Parent.Display.StartsWith("System.Numerics.I", StringComparison.Ordinal) &&
            !call.Parent.DefinitionName.StartsWith("System.Numerics.I", StringComparison.Ordinal)) return false;
        // Custom static-interface implementations have their own executable
        // bodies. Only the built-in numeric representations can use IL arithmetic.
        if (!TypePlan.IsFrameworkAssembly(call.Parent.ReferenceAssemblyName ?? "") ||
            ctx.ConstrainedType is not { } numeric || !TypePlan.IsPrimitiveValueType(numeric)) return false;
        if (call.Name == "get_Zero" || call.Name == "get_AdditiveIdentity" || call.Name == "get_One" ||
            call.Name == "get_MultiplicativeIdentity")
        {
            var type = numeric;
            var op = call.Name is "get_One" or "get_MultiplicativeIdentity" ? 1 : 0;
            var opSlot = LiteralArgument(ref ctx, op);
            var tag = LiteralArgument(ref ctx, TypePlan.RuntimeTypeTag(type));
            var resultType = StackTypeOf(type);
            AddRuntime(ref ctx, RuntimeOp.GenericMathIdentity, [opSlot, tag], resultType, type);
            handled = true;
            return true;
        }

        if (call.Name is "CreateChecked" or "CreateTruncating" && call.Signature.ParameterTypes is [var source] &&
            TypePlan.IsPrimitiveValueType(source))
        {
            if (!ctx.TryPop(instruction, out var input, out _)) return true;
            LowerNumericConversion(ref ctx, source, numeric, input, call.Name == "CreateChecked");
            handled = true;
            return true;
        }

        var checkedOp = call.Name.StartsWith("op_Checked", StringComparison.Ordinal);
        var name = checkedOp ? "op_" + call.Name["op_Checked".Length..] : call.Name;
        if (name is "op_Addition" or "op_Subtraction" or "op_Multiply" or "op_Division" or "op_Modulus" or
            "op_BitwiseAnd" or "op_BitwiseOr" or "op_ExclusiveOr" or "op_LeftShift" or "op_RightShift" or "op_UnsignedRightShift")
        {
            if (!TryPopArgs(ref ctx, instruction, 2, out var args)) return true;
            LowerNumericBinary(ref ctx, numeric, name, checkedOp, args[0], args[1]);
            handled = true;
            return true;
        }

        if (checkedOp && name is "op_UnaryNegation" or "op_Increment" or "op_Decrement")
        {
            if (!ctx.TryPop(instruction, out var input, out _)) return true;
            bool negate = name == "op_UnaryNegation";
            var stack = StackTypeOf(numeric);
            int unit = negate ? 0 : 1;
            int constant = -1 - ctx.Ops.Count;
            ctx.Ops.Add(new IrLoadConst(constant, stack, stack is StackType.Int64 or StackType.NativeInt
                ? (object)(long)unit : unit));
            LowerNumericBinary(ref ctx, numeric, name == "op_Increment" ? "op_Addition" : "op_Subtraction",
                true, negate ? constant : input, negate ? input : constant);
            handled = true;
            return true;
        }

        if (call.Name is "op_UnaryPlus" or "op_UnaryNegation" or "op_Increment" or "op_Decrement" or
            "Abs" or "IsZero" or "IsOne")
        {
            var type = numeric;
            var op = call.Name switch
            {
                "op_UnaryNegation" => 1, "op_UnaryPlus" => 2, "op_Increment" => 3, "op_Decrement" => 4,
                "Abs" => 5, "IsZero" => 6, _ => 7
            };
            if (!TryPopArgs(ref ctx, instruction, 1, out var args)) { handled = false; return true; }
            var opSlot = LiteralArgument(ref ctx, op);
            var tag = LiteralArgument(ref ctx, TypePlan.RuntimeTypeTag(type));
            var resultType = call.Name is "IsZero" or "IsOne" ? StackType.Int32 : StackTypeOf(type);
            AddRuntime(ref ctx, RuntimeOp.GenericMathUnary, [opSlot, tag, args[0]], resultType, call.Signature.ReturnType);
            handled = true;
            return true;
        }

        if (call.Name is "op_Equality" or "op_Inequality" or "op_LessThan" or "op_LessThanOrEqual" or
            "op_GreaterThan" or "op_GreaterThanOrEqual")
        {
            var type = numeric;
            var op = call.Name switch
            {
                "op_Equality" => 6, "op_Inequality" => 7, "op_LessThan" => 8, "op_LessThanOrEqual" => 9,
                "op_GreaterThan" => 10, _ => 11
            };
            if (!TryPopArgs(ref ctx, instruction, 2, out var args)) { handled = false; return true; }
            var opSlot = LiteralArgument(ref ctx, op);
            var tag = LiteralArgument(ref ctx, TypePlan.RuntimeTypeTag(type));
            AddRuntime(ref ctx, RuntimeOp.GenericMathCompare, [opSlot, tag, args[0], args[1]],
                StackType.Int32, call.Signature.ReturnType);
            handled = true;
            return true;
        }
        return false;
    }

    private static bool TryLowerValueTupleCall(ref LowerContext ctx, IlInstruction instruction, RawCall call,
        bool create, out bool handled)
    {
        handled = false;
        var receiver = call.Parent.DefinitionName == "System.Object" && ctx.ConstrainedType is { } constrained
            ? constrained : call.Parent;
        if (!IsValueTuple(receiver)) return false;

        bool factory = call.Name == "Create" && !call.Signature.Header.IsInstance;
        if (call.Name == ".ctor" || factory)
        {
            var tupleType = factory ? call.Signature.ReturnType : call.Parent;
            int count = call.Signature.ParameterTypes.Length;
            if (count > 8 || !TryPopArgs(ref ctx, instruction, count, out var args)) return true;
            int pad = LiteralArgument(ref ctx, null);
            // Create<T1,...,T8> receives T8, whereas the eight-argument
            // constructor already receives a nested ValueTuple as Rest.
            if (factory && count == 8)
            {
                int restTag = LiteralArgument(ref ctx, TypePlan.RuntimeTypeTag(tupleType.Args[7]));
                int one = LiteralArgument(ref ctx, 1);
                int rest = -1 - ctx.Ops.Count;
                ctx.Ops.Add(new IrRuntimeCall(rest, StackType.ValueType, RuntimeOp.TupleCreate,
                    [restTag, one, args[7], pad, pad, pad, pad, pad, pad, pad]));
                args[7] = rest;
            }
            AddRuntime(ref ctx, RuntimeOp.TupleCreate,
                [LiteralArgument(ref ctx, TypePlan.RuntimeTypeTag(tupleType)), LiteralArgument(ref ctx, count),
                 .. args, .. Enumerable.Repeat(pad, 8 - count)], StackType.ValueType, tupleType);
            handled = factory || create || StoreConstructedValue(ref ctx, instruction, tupleType);
            return true;
        }
        if (create || !call.Signature.Header.IsInstance) return false;
        RuntimeOp? operation = (call.Name, call.Signature.ParameterTypes.Length) switch
        {
            ("Equals", 1) => RuntimeOp.ValueEquals,
            ("GetHashCode", 0) => RuntimeOp.ValueHash,
            ("ToString", 0) => RuntimeOp.ValueToString,
            _ => null
        };
        if (operation is null) return false;
        if (!TryPopArgs(ref ctx, instruction, call.Signature.ParameterTypes.Length + 1, out var operands)) return true;
        var tag = LiteralArgument(ref ctx, TypePlan.RuntimeTypeTag(receiver));
        AddRuntime(ref ctx, operation.Value, [.. operands, tag],
            StackTypeOf(call.Signature.ReturnType), call.Signature.ReturnType);
        handled = true;
        return true;
    }

    private static bool IsValueTuple(TypeInfo type) =>
        TypePlan.IsFrameworkAssembly(type.ReferenceAssemblyName ?? type.Owner?.Name ?? "") &&
        (type.DefinitionName == "System.ValueTuple" || type.DefinitionName.StartsWith("System.ValueTuple`", StringComparison.Ordinal));

    private static TypeInfo? ValueTupleFieldType(TypeInfo tuple, string fieldName)
    {
        if (fieldName == "Rest") return tuple.Args.Length >= 8 ? tuple.Args[7] : null;
        if (fieldName.StartsWith("Item", StringComparison.Ordinal) &&
            int.TryParse(fieldName.AsSpan(4), NumberStyles.None, CultureInfo.InvariantCulture, out var index) &&
            index >= 1 && index <= tuple.Args.Length)
            return tuple.Args[index - 1];
        return null;
    }

    // Called by LowerFieldAccess before framework field rejection. ValueTuple
    // fields live on the runtime tuple object and use explicit slot indices.
    private static bool? LanguageFieldAccess(ref LowerContext ctx, IlInstruction instruction)
    {
        var metadata = ctx.OwnerAssembly.Metadata;
        if (metadata.EntityHandleOrNull(instruction.Operand.Token) is not { Kind: HandleKind.MemberReference } handle)
            return null;
        var member = metadata.GetMemberReference((MemberReferenceHandle)handle);
        var parent = TokenResolver.TypeOf(ctx.OwnerAssembly, member.Parent, ctx.Formatter, ctx.Inst);
        if (!IsValueTuple(parent)) return null;
        var name = metadata.GetString(member.Name);
        if (name != "Rest" && !(name.StartsWith("Item", StringComparison.Ordinal) &&
            int.TryParse(name.AsSpan(4), NumberStyles.None, CultureInfo.InvariantCulture, out var fieldIndex) &&
            fieldIndex is >= 1 and <= 7)) return null;
        var fieldType = ValueTupleFieldType(parent, name);
        if (fieldType is null)
        {
            try { fieldType = member.DecodeFieldSignature(ctx.Formatter, new Instantiation(parent.Args, [])); }
            catch { return null; }
        }
        var index = name == "Rest" ? 8 : int.Parse(name.AsSpan(4), CultureInfo.InvariantCulture);
        var clone = TypePlan.IsStructType(ctx.Set, fieldType, ctx.Formatter);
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
