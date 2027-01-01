using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static bool? NullableCall(ref LowerContext ctx, IlInstruction instruction, RawCall call, bool create)
    {
        if (!create && call.IsSpecification)
        {
            var method = call.Name;
            if (method is not ("Compare" or "Equals") ||
                !NullableTypeInfo.IsStaticHelper(ctx.Set, ctx.OwnerAssembly, call.Parent)) return null;
            var args = call.MethodArgs;
            var sig = call.Signature;
            var key = call.FullSignature;
            if (sig.Header.IsInstance || sig.GenericParameterCount != 1 ||
                !FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly, sig.ReturnType,
                    PrimitiveSignature.Decode(method == "Compare" ? PrimitiveTypeCode.Int32 : PrimitiveTypeCode.Boolean)) ||
                args.Length != 1 || args[0].IsGenericParameter ||
                sig.ParameterTypes is not [var first, var second] ||
                !NullableTypeInfo.TryGetUnderlying(ctx.Set, first, out var a) ||
                !NullableTypeInfo.TryGetUnderlying(ctx.Set, second, out var b) ||
                !FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly, a, b) ||
                !FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly, a, args[0]))
                return ctx.CallError(instruction, key, DiagnosticIds.UnmappedApi, "未映射的 Nullable 比较");
            // 受信的 bigint 载体直接保存有序值，包含 Int128 和 UInt128。与使用有符号 i8
            // 栈槽的 ulong 不同，这些载体无需重新解释符号位。四字 decimal 仍需十进制比较。
            var compare = method == "Compare";
            var storage = ctx.Formatter.EnumStorage(a) ?? a;
            var primitive = TypeFacts.IsPrimitiveValueType(storage);
            var carrier = primitive ? null : BindingTable.Carrier(ctx.Set, a);
            if (!primitive && carrier is not (ValueCarrier.BigInt or ValueCarrier.Decimal) &&
                (compare || !TypeFacts.IsValueType(ctx.Set, a, ctx.Formatter)))
                return ctx.CallError(instruction, key, DiagnosticIds.UnmappedApi, "未映射的 Nullable 比较");
            var right = ctx.Pop();
            var left = ctx.Pop();
            // 窄整数（含 char 和枚举）的 CompareTo 返回精确差值。相等比较无需保留这个差值。
            var layout = PrimitiveStorage.FromType(storage);
            if (compare && (layout.NeedsSignedRead || layout.IsNarrowInteger ||
                TypeShapeInfo.PrimitiveCode(storage) == PrimitiveTypeCode.UIntPtr) ||
                !primitive && carrier != ValueCarrier.BigInt)
                AddRuntime(ref ctx, compare ? RuntimeOp.NullableCompareTyped : RuntimeOp.NullableEqualsTyped,
                    [left, right, LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(storage))], StackType.Int32, sig.ReturnType);
            else
                AddRuntime(ref ctx, compare ? RuntimeOp.NullableCompare : RuntimeOp.NullableEquals,
                    [left, right], StackType.Int32, sig.ReturnType);
            return true;
        }
        if (call.IsSpecification || call.Member?.Parent.Kind != HandleKind.TypeSpecification) return null;
        var type = call.Parent;
        if (!NullableTypeInfo.TryGetUnderlying(ctx.Set, type, out var element)) return null;
        var signature = call.Signature;
        var name = call.Name;
        var full = call.FullSignature;
        var parameters = signature.ParameterTypes;
        if (!signature.Header.IsInstance || signature.GenericParameterCount != 0 ||
            parameters.Length > 1 || parameters.Length == 1 &&
            !FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly, parameters[0], element))
            return null;
        var clone = TypeFacts.NeedsValueCopy(ctx.Set, element, ctx.Formatter);
        if (name == ".ctor" && parameters.Length == 1 &&
            FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly, signature.ReturnType, TypeInfo.Void))
        {
            var input = ctx.Pop();
            if (TypeShapeInfo.PrimitiveCode(element) == PrimitiveTypeCode.Boolean)
                ctx.Ops.Add(new IrUnary(input, StackType.Int32, IrUnaryOp.ToBoolean, input));
            int result = ctx.Push(StackType.Object, exactType: type);
            // 构造先取得独立载荷。后续可空值本身的按值传递由统一的存储复制规则负责。
            if (clone) ctx.Ops.Add(new IrRuntimeCall(result, StackType.Object, RuntimeOp.CopyValue, [input]));
            else ctx.Ops.Add(new IrCopy(result, StackType.Object, input));
            return create || StoreConstructedValue(ref ctx, type);
        }
        if (create) return null;
        if (name == "get_HasValue" && parameters.IsEmpty &&
            TypeShapeInfo.PrimitiveCode(signature.ReturnType) == PrimitiveTypeCode.Boolean)
        {
            var cell = ctx.Pop();
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Int32), StackType.Int32, RuntimeOp.NullableHasValue, [cell]));
            return true;
        }
        if (!FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly, signature.ReturnType, element) ||
            !(name == "GetValueOrDefault" || name == "get_Value" && parameters.IsEmpty))
            return ctx.CallError(instruction, full, DiagnosticIds.UnmappedApi, "未映射的 Nullable 成员");
        var defaulted = name == "GetValueOrDefault";
        int fallback = -1;
        if (defaulted)
        {
            if (NullableTypeInfo.NeedsDefault(ctx.Set, ctx.OwnerAssembly, element, name, signature) &&
                !PushDefault(ref ctx, instruction, element)) return false;
            fallback = ctx.Pop();
            if (!parameters.IsEmpty && TypeShapeInfo.PrimitiveCode(element) == PrimitiveTypeCode.Boolean)
                ctx.Ops.Add(new IrUnary(fallback, StackType.Int32, IrUnaryOp.ToBoolean, fallback));
        }
        var receiver = ctx.Pop();
        var stack = StorageStack(ctx.Formatter, element, clone);
        ctx.Ops.Add(new IrRuntimeCall(ctx.Push(stack, isStruct: clone, exactType: element),
            stack, defaulted ? RuntimeOp.NullableDefault : RuntimeOp.NullableValue,
            defaulted ? [receiver, fallback] : [receiver], CloneReturn: clone));
        return true;
    }
}
