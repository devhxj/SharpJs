using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Il;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    /// <summary>受约束的 Object.ToString 以闭合值类型重新查询，保留显式拒绝和用户覆盖。</summary>
    private static bool? ConstrainedString(ref LowerContext ctx, IlInstruction insn, RawCall call)
    {
        if (ctx.ConstrainedType is not { } receiver || call.Name != nameof(object.ToString) ||
            TypeShapeInfo.PrimitiveCode(call.Parent) != PrimitiveTypeCode.Object ||
            call.Signature is not { Header.IsInstance: true, ParameterTypes: [], ReturnType.Display: "string" })
            return null;
        bool primitive = TypeFacts.IsPrimitiveValueType(receiver);
        if (!primitive && !FrameworkAssembly.IsFramework(receiver.DeclaredAssemblyName)) return null;
        var key = Naming.MethodSignatureText(call.Signature, receiver.Display + "::" + call.Name);
        if (ctx.Bindings.TryGet(key, out var binding))
            return LowerBindingCall(ref ctx, insn, binding, key, call.Signature.ParameterTypes,
                call.Signature.ReturnType, hasReceiver: true);
        if (primitive)
        {
            if (!ctx.TryPop(insn, out var value, out _)) return false;
            AddRuntime(ref ctx, RuntimeOp.PrimitiveString, [value, LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(receiver))],
                StackType.Object, call.Signature.ReturnType);
            return true;
        }
        return null;
    }
}
