using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    // Only a constructed framework Nullable<T> MemberRef is eligible. A
    // registered binding takes precedence, including explicit refusals.
    private static bool? NullableCall(ref LowerContext ctx, IlInstruction instruction, bool create)
    {
        var metadata = ctx.OwnerAssembly.Metadata;
        if (metadata.EntityHandleOrNull(instruction.Operand.Token) is not { } handle) return null;
        if (!create && handle.Kind == HandleKind.MethodSpecification)
        {
            var spec = metadata.GetMethodSpecification((MethodSpecificationHandle)handle);
            if (spec.Method.Kind != HandleKind.MemberReference) return null;
            var member = metadata.GetMemberReference((MemberReferenceHandle)spec.Method);
            if (!(metadata.StringComparer.Equals(member.Name, "Compare") || metadata.StringComparer.Equals(member.Name, "Equals")))
                return null;
            var parent = TokenResolver.TypeOf(ctx.OwnerAssembly, member.Parent, ctx.Formatter, ctx.Inst);
            if (!NullableTypeInfo.IsStaticHelper(parent)) return null;
            var args = spec.DecodeSignature(ctx.Formatter, ctx.Inst);
            var sig = member.DecodeMethodSignature(ctx.Formatter, new Instantiation([], args));
            var method = metadata.GetString(member.Name);
            var key = Naming.MethodSignatureText(sig, parent.Display + "::" + method);
            if (ctx.Bindings.TryGetCall(key, sig, method, null, out _, out _)) return null;
            if (sig.Header.IsInstance || sig.GenericParameterCount != 1 ||
                sig.ReturnType.Display != (method == "Compare" ? "int32" : "bool") ||
                args.Length != 1 || args[0].IsGenericParameter ||
                sig.ParameterTypes is not [var first, var second] ||
                !NullableTypeInfo.TryGetUnderlying(ctx.Set, first, out var a) ||
                !NullableTypeInfo.TryGetUnderlying(ctx.Set, second, out var b) ||
                a.Display != b.Display || a.Display != args[0].Display ||
                !(TypePlan.IsPrimitiveValueType(a) || a.Display == "System.Decimal" ||
                    method == "Equals" && TypePlan.IsValueType(ctx.Set, a, ctx.Formatter)))
                return ctx.Error(DiagnosticIds.UnmappedApi, $"未映射的 Nullable 比较 {key}。");
            if (!ctx.TryPop(instruction, out var right, out _) || !ctx.TryPop(instruction, out var left, out _)) return false;
            var tag = TypePlan.RuntimeTypeTag(a);
            var compare = method == "Compare";
            if (tag is "System.UInt32" or "System.UInt64" or "System.UIntPtr" or "System.Decimal" ||
                !compare && !TypePlan.IsPrimitiveValueType(a))
                AddRuntime(ref ctx, compare ? RuntimeOp.NullableCompareTyped : RuntimeOp.NullableEqualsTyped,
                    [left, right, LiteralArgument(ref ctx, tag)], StackType.Int32, sig.ReturnType);
            else
                AddRuntime(ref ctx, compare ? RuntimeOp.NullableCompare : RuntimeOp.NullableEquals,
                    [left, right], StackType.Int32, sig.ReturnType);
            return true;
        }
        if (handle.Kind != HandleKind.MemberReference) return null;
        var reference = metadata.GetMemberReference((MemberReferenceHandle)handle);
        if (reference.Parent.Kind != HandleKind.TypeSpecification) return null;
        var type = TokenResolver.TypeOf(ctx.OwnerAssembly, reference.Parent, ctx.Formatter, ctx.Inst);
        if (!NullableTypeInfo.TryGetUnderlying(ctx.Set, type, out var element)) return null;
        var signature = reference.DecodeMethodSignature(ctx.Formatter, new Instantiation(type.Args, []));
        var name = metadata.GetString(reference.Name);
        var full = Naming.MethodSignatureText(signature, type.Display + "::" + name);
        if (ctx.Bindings.TryGetCall(full, signature, name, null, out _, out _)) return null;
        var parameters = signature.ParameterTypes;
        if (!signature.Header.IsInstance || signature.GenericParameterCount != 0 ||
            parameters.Length > 1 || parameters.Length == 1 && parameters[0].Display != element.Display)
            return null;
        var clone = TypePlan.IsStructType(ctx.Set, element, ctx.Formatter);
        if (name == ".ctor" && parameters.Length == 1 && signature.ReturnType.Display == "void")
        {
            if (!ctx.TryPop(instruction, out var input, out _)) return false;
            if (element.Display == "bool") ctx.Ops.Add(new IrUnary(input, StackType.Int32, IrUnaryOp.ToBoolean, input));
            int result = ctx.Push(StackType.Object, exactType: type);
            // A nullable owns its value. The only way to recover the payload
            // by value also copies it, so copies of the wrapper may be shared.
            if (clone) ctx.Ops.Add(new IrRuntimeCall(result, StackType.Object, RuntimeOp.CopyValue, [input]));
            else ctx.Ops.Add(new IrCopy(result, StackType.Object, input));
            if (create) return true;
            if (!ctx.TryPop(instruction, out _, out _) || !ctx.TryPop(instruction, out var address, out _)) return false;
            ctx.Ops.Add(new IrStoreIndirect(address, result, false, MarshallingTable.For(type)));
            return true;
        }
        if (create) return null;
        if (name == "get_HasValue" && parameters.IsEmpty && signature.ReturnType.Display == "bool")
        {
            if (!ctx.TryPop(instruction, out var cell, out _)) return false;
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Int32), StackType.Int32, RuntimeOp.NullableHasValue, [cell]));
            return true;
        }
        if (signature.ReturnType.Display != element.Display ||
            !(name == "GetValueOrDefault" || name == "get_Value" && parameters.IsEmpty))
            return ctx.Error(DiagnosticIds.UnmappedApi, $"未映射的 Nullable 成员 {full}。");
        var defaulted = name == "GetValueOrDefault";
        int fallback = -1;
        if (defaulted)
        {
            if (parameters.IsEmpty && !PushDefault(ref ctx, instruction, element)) return false;
            if (!ctx.TryPop(instruction, out fallback, out _)) return false;
            if (!parameters.IsEmpty && element.Display == "bool")
                ctx.Ops.Add(new IrUnary(fallback, StackType.Int32, IrUnaryOp.ToBoolean, fallback));
        }
        if (!ctx.TryPop(instruction, out var receiver, out _)) return false;
        var stack = clone ? StackType.ValueType : StackTypeOf(element);
        ctx.Ops.Add(new IrRuntimeCall(ctx.Push(stack, element.Display == "float32", clone, exactType: element),
            stack, defaulted ? RuntimeOp.NullableDefault : RuntimeOp.NullableValue,
            defaulted ? [receiver, fallback] : [receiver], CloneReturn: clone));
        return true;
    }
}
