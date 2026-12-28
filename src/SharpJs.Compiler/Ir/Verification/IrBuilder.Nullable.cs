using System.Reflection.Metadata;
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
                !FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly, a, args[0]) ||
                !(TypeFacts.IsPrimitiveValueType(a) ||
                    FrameworkTypeInfo.IsCoreIdentity(ctx.Set, ctx.OwnerAssembly, a, "System.Decimal") ||
                    method == "Equals" && TypeFacts.IsValueType(ctx.Set, a, ctx.Formatter)))
                return ctx.Error(DiagnosticIds.UnmappedApi, $"未映射的 Nullable 比较 {key}。");
            if (!ctx.TryPop(instruction, out var right, out _) || !ctx.TryPop(instruction, out var left, out _)) return false;
            var tag = TypeFacts.RuntimeTypeTag(a);
            var compare = method == "Compare";
            if (TypeShapeInfo.PrimitiveCode(a) is PrimitiveTypeCode.UInt32 or PrimitiveTypeCode.UInt64 or
                    PrimitiveTypeCode.UIntPtr ||
                FrameworkTypeInfo.IsCoreIdentity(ctx.Set, ctx.OwnerAssembly, a, "System.Decimal") ||
                !compare && !TypeFacts.IsPrimitiveValueType(a))
                AddRuntime(ref ctx, compare ? RuntimeOp.NullableCompareTyped : RuntimeOp.NullableEqualsTyped,
                    [left, right, LiteralArgument(ref ctx, tag)], StackType.Int32, sig.ReturnType);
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
            if (!ctx.TryPop(instruction, out var input, out _)) return false;
            if (TypeShapeInfo.PrimitiveCode(element) == PrimitiveTypeCode.Boolean)
                ctx.Ops.Add(new IrUnary(input, StackType.Int32, IrUnaryOp.ToBoolean, input));
            int result = ctx.Push(StackType.Object, exactType: type);
            // A nullable owns its value. The only way to recover the payload
            // by value also copies it, so copies of the wrapper may be shared.
            if (clone) ctx.Ops.Add(new IrRuntimeCall(result, StackType.Object, RuntimeOp.CopyValue, [input]));
            else ctx.Ops.Add(new IrCopy(result, StackType.Object, input));
            return create || StoreConstructedValue(ref ctx, instruction, type);
        }
        if (create) return null;
        if (name == "get_HasValue" && parameters.IsEmpty &&
            TypeShapeInfo.PrimitiveCode(signature.ReturnType) == PrimitiveTypeCode.Boolean)
        {
            if (!ctx.TryPop(instruction, out var cell, out _)) return false;
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Int32), StackType.Int32, RuntimeOp.NullableHasValue, [cell]));
            return true;
        }
        if (!FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly, signature.ReturnType, element) ||
            !(name == "GetValueOrDefault" || name == "get_Value" && parameters.IsEmpty))
            return ctx.Error(DiagnosticIds.UnmappedApi, $"未映射的 Nullable 成员 {full}。");
        var defaulted = name == "GetValueOrDefault";
        int fallback = -1;
        if (defaulted)
        {
            if (NullableTypeInfo.NeedsDefault(ctx.Set, ctx.OwnerAssembly, element, name, signature) &&
                !PushDefault(ref ctx, instruction, element)) return false;
            if (!ctx.TryPop(instruction, out fallback, out _)) return false;
            if (!parameters.IsEmpty && TypeShapeInfo.PrimitiveCode(element) == PrimitiveTypeCode.Boolean)
                ctx.Ops.Add(new IrUnary(fallback, StackType.Int32, IrUnaryOp.ToBoolean, fallback));
        }
        if (!ctx.TryPop(instruction, out var receiver, out _)) return false;
        var stack = clone ? StackType.ValueType : StackTypeOf(element);
        ctx.Ops.Add(new IrRuntimeCall(ctx.Push(stack, TypeShapeInfo.PrimitiveCode(element) == PrimitiveTypeCode.Single,
                clone, exactType: element),
            stack, defaulted ? RuntimeOp.NullableDefault : RuntimeOp.NullableValue,
            defaulted ? [receiver, fallback] : [receiver], CloneReturn: clone));
        return true;
    }
}
