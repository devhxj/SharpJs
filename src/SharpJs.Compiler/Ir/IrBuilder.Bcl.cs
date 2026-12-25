using System.Reflection.Metadata;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    // A non-CIL operand lives only inside this site's binding expansion.
    // It must never change the verifier's stack height or reuse an input.
    private static int LiteralArgument(ref LowerContext ctx, object? value)
    {
        var slot = -1 - ctx.Ops.Count;
        ctx.Ops.Add(new IrLoadConst(slot, value is int ? StackType.Int32 : StackType.Object, value));
        return slot;
    }

    private static bool? BclField(ref LowerContext ctx, IlInstruction insn)
    {
        if (insn.OpCode.Mnemonic is not ("ldsfld" or "ldsflda")) return null;
        var metadata = ctx.OwnerAssembly.Metadata;
        if (metadata.EntityHandleOrNull(insn.Operand.Token) is not { Kind: HandleKind.MemberReference } handle) return null;
        var member = metadata.GetMemberReference((MemberReferenceHandle)handle);
        if (!metadata.StringComparer.Equals(member.Name, "Empty")) return null;
        var type = TokenResolver.TypeOf(ctx.OwnerAssembly, member.Parent, ctx.Formatter, ctx.Inst);
        if (type.Display != "System.Guid" || !TypePlan.IsFrameworkAssembly(type.ReferenceAssemblyName ?? "")) return null;
        var result = insn.OpCode.Mnemonic == "ldsflda" ? StackType.ManagedRef : StackType.ValueType;
        ctx.Ops.Add(new IrRuntimeCall(ctx.Push(result, exactType: type), result, RuntimeOp.BclGuidEmpty, []));
        return true;
    }

    private static bool? BclCall(ref LowerContext ctx, IlInstruction insn, bool create)
    {
        if (!TryReadRawCall(ref ctx, insn, out var call) ||
            !TypePlan.IsFrameworkAssembly(call.Parent.ReferenceAssemblyName ?? "") || HasBinding(ref ctx, call)) return null;
        const string handler = "System.Runtime.CompilerServices.DefaultInterpolatedStringHandler";
        const string date = "System.DateTime";
        const string guid = "System.Guid";
        const string atomic = "System.Threading.Interlocked";
        var p = call.Signature.ParameterTypes;
        var name = call.Name;
        var type = call.Parent.Display;
        if (type is "System.Object" or "object" && ctx.ConstrainedType?.Display == guid && name == "ToString")
            type = guid;
        RuntimeOp? operation = (type, name, p) switch
        {
            (handler, ".ctor", [{ Display: "int32" }, { Display: "int32" }]) => RuntimeOp.BclInterpolatedHandlerCreate,
            (handler, "AppendLiteral", [_]) => RuntimeOp.BclInterpolatedAppendLiteral,
            (handler, "AppendFormatted", [_, { Display: "string" }]) => RuntimeOp.BclInterpolatedAppendFormatted,
            (handler, "AppendFormatted", [_, { Display: "int32" }, { Display: "string" }]) => RuntimeOp.AppendAligned,
            ("System.Runtime.CompilerServices.RuntimeHelpers", "EnsureSufficientExecutionStack", []) => RuntimeOp.EnsureExecutionStack,
            (handler, "ToStringAndClear", []) => RuntimeOp.BclInterpolatedToStringAndClear,
            ("System.Int32", "TryParse", [{ Display: "string" }, { Display: "int32&" }]) => RuntimeOp.BclIntTryParse,
            (guid, ".ctor" or "Parse", [{ Display: "string" }]) => RuntimeOp.BclGuidParse,
            (guid, "ToString", []) => RuntimeOp.BclGuidToString,
            (guid, "NewGuid", []) => RuntimeOp.BclGuidNew,
            (guid, "op_Equality", [_, _]) or (guid, "Equals", [_]) => RuntimeOp.BclGuidEquals,
            (date, ".ctor", [{ Display: "int64" }]) => RuntimeOp.BclDateTimeFromTicks,
            (date, ".ctor", [_, _, _, _, _, _, _]) when p.All(t => t.Display == "int32") => RuntimeOp.BclDateTimeCreate,
            (date, "get_Day", []) => RuntimeOp.BclDateTimeDay,
            (date, "AddDays", [{ Display: "float64" }]) => RuntimeOp.AddDateDays,
            ("System.Array", "Copy", [_, { Display: "int32" }, _, { Display: "int32" }, { Display: "int32" }]) => RuntimeOp.CopyArrayRange,
            ("System.Array", "Copy", [_, _, { Display: "int32" }]) => RuntimeOp.CopyArray,
            ("System.String", "Contains", [{ Display: "string" }, { Display: "System.StringComparison" }]) => RuntimeOp.ContainsStringComparison,
            (date, "get_Year", []) => RuntimeOp.BclDateTimeYear,
            (date, "get_Month", []) => RuntimeOp.BclDateTimeMonth,
            (date, "get_Hour", []) => RuntimeOp.BclDateTimeHour,
            (date, "get_Minute", []) => RuntimeOp.BclDateTimeMinute,
            (date, "get_Second", []) => RuntimeOp.BclDateTimeSecond,
            (date, "get_Millisecond", []) => RuntimeOp.BclDateTimeMillisecond,
            (date, "get_DayOfWeek", []) => RuntimeOp.BclDateTimeDayOfWeek,
            (date, "get_DayOfYear", []) => RuntimeOp.BclDateTimeDayOfYear,
            (date, "get_Ticks", []) => RuntimeOp.BclDateTimeTicks,
            (date, "op_Equality", [_, _]) or (date, "Equals", [_]) => RuntimeOp.BclDateTimeEquals,
            (atomic, "CompareExchange", [_, _, _]) => RuntimeOp.BclInterlockedCompareExchange,
            (atomic, "Exchange", [_, _]) => RuntimeOp.BclInterlockedExchange,
            (atomic, "Increment", [{ Display: "int32&" }]) => RuntimeOp.BclInterlockedIncrement,
            (atomic, "Decrement", [{ Display: "int32&" }]) => RuntimeOp.BclInterlockedDecrement,
            ("System.Text.Json.JsonSerializer", "Serialize", [_, { Display: "System.Text.Json.JsonSerializerOptions" }])
                when call.Signature.ReturnType.Display == "string" => RuntimeOp.BclJsonSerialize,
            _ => null
        };
        if (operation != null) return LowerIntrinsic(ref ctx, insn, call, operation.Value, create);
        if (type == handler && name == "AppendFormatted" && p is [_, { Display: "int32" }])
        {
            if (!TryPopArgs(ref ctx, insn, 3, out var args)) return false;
            AddRuntime(ref ctx, RuntimeOp.AppendAligned, [.. args, LiteralArgument(ref ctx, null)], null);
            return true;
        }
        if (name == "ToString" && p.IsEmpty && call.Signature.Header.IsInstance &&
            ctx.ConstrainedType is { } primitive && TypePlan.IsPrimitiveValueType(primitive))
        {
            if (!ctx.TryPop(insn, out var value, out _)) return false;
            AddRuntime(ref ctx, RuntimeOp.PrimitiveString, [value, LiteralArgument(ref ctx, TypePlan.RuntimeTypeTag(primitive))],
                StackType.Object, call.Signature.ReturnType);
            return true;
        }
        if (type == handler && name == "AppendFormatted" && p.Length == 1)
        {
            if (!TryPopArgs(ref ctx, insn, 2, out var args)) return false;
            AddRuntime(ref ctx, RuntimeOp.BclInterpolatedAppendFormatted, [.. args, LiteralArgument(ref ctx, null)], null);
            return true;
        }
        if (type == date && name == ".ctor" && p.Length is 3 or 6 && p.All(t => t.Display == "int32"))
        {
            if (!TryPopArgs(ref ctx, insn, p.Length, out var args)) return false;
            int zero = LiteralArgument(ref ctx, 0);
            AddRuntime(ref ctx, RuntimeOp.BclDateTimeCreate, [.. args, .. Enumerable.Repeat(zero, 7 - p.Length)],
                StackType.ValueType, call.Parent);
            return create || StoreConstructedValue(ref ctx, insn, call.Parent);
        }
        if (type == "System.String" && name == "Split" && p.Length is >= 1 and <= 3)
        {
            operation = p[0].Display switch
            {
                "char" => RuntimeOp.BclStringSplitChar,
                "char[]" => RuntimeOp.BclStringSplitChars,
                "string" => RuntimeOp.BclStringSplitString,
                _ => null
            };
            if (operation == null) return null;
            if (!TryPopArgs(ref ctx, insn, p.Length + 1, out var args)) return false;
            int count = p.Length > 1 && p[1].Display == "int32" ? args[2] : LiteralArgument(ref ctx, int.MaxValue);
            int options = p[^1].Display == "System.StringSplitOptions" ? args[^1] : LiteralArgument(ref ctx, 0);
            AddRuntime(ref ctx, operation.Value, [args[0], args[1], count, options], StackType.Object, call.Signature.ReturnType);
            return true;
        }
        return null;
    }

    private static bool StoreConstructedValue(ref LowerContext ctx, IlInstruction insn, TypeInfo type)
    {
        if (!ctx.TryPop(insn, out var value, out _) || !ctx.TryPop(insn, out var address, out _)) return false;
        ctx.Ops.Add(new IrStoreIndirect(address, value, NeedsClone: false, MarshallingTable.For(type)));
        return true;
    }
}
