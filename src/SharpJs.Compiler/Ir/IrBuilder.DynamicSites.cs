using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    internal static bool IsExpressionFactory(TypeInfo parent, string name) =>
        parent.DefinitionName == "System.Reflection.FieldInfo" && name == "GetFieldFromHandle" &&
            Emit.TypePlan.IsFrameworkAssembly(parent.ReferenceAssemblyName ?? "") ||
        parent.ReferenceAssemblyName is "System.Linq.Expressions" or "System.Core" &&
        (parent.DefinitionName == "System.Linq.Expressions.Expression" &&
            name is "Parameter" or "Convert" or "ConvertChecked" or "Lambda" or "Constant" or "Field" or
                "Add" or "Subtract" or "Multiply" or "AddChecked" or "SubtractChecked" or "MultiplyChecked" or
                "Divide" or "Modulo" or "And" or "Or" or "ExclusiveOr" ||
         parent.DefinitionName == "System.Linq.Expressions.Expression`1" && name == "Compile");

    // These calls are executable only if TransformExpressionTrees consumes
    // their entire protocol. An unrecovered call has no executable binding.
    private static bool? ExpressionFactory(ref LowerContext ctx, IlInstruction insn)
    {
        if (!TryReadRawCall(ref ctx, insn, out var call) || !IsExpressionFactory(call.Parent, call.Name) ||
            HasBinding(ref ctx, call)) return null;
        if (!TryPopArgs(ref ctx, insn, call.Signature.ParameterTypes.Length +
                (call.Signature.Header.IsInstance ? 1 : 0), out _)) return false;
        ctx.Push(StackType.Object, exactType: call.Signature.ReturnType);
        return true;
    }

    internal static bool IsDynamicSiteFactory(TypeInfo parent, string name) =>
        parent.ReferenceAssemblyName switch
        {
            "Microsoft.CSharp" => parent.DefinitionName switch
            {
                "Microsoft.CSharp.RuntimeBinder.CSharpArgumentInfo" => name == "Create",
                "Microsoft.CSharp.RuntimeBinder.Binder" => name is "BinaryOperation" or "Convert" or "GetIndex"
                    or "GetMember" or "Invoke" or "InvokeConstructor" or "InvokeMember" or "IsEvent"
                    or "SetIndex" or "SetMember" or "UnaryOperation",
                _ => false
            },
            "System.Linq.Expressions" or "System.Core" => name == "Create" &&
                parent.DefinitionName == "System.Runtime.CompilerServices.CallSite`1",
            _ => false
        };

    // Verify factory calls as CIL, without assigning them a JS binding. The
    // upstream transform must consume the entire call-site protocol. A factory
    // that survives recovery has no BoundCall, so translation fails at its IL
    // offset instead of emitting a call into a non-existent framework module.
    private static bool? DynamicSiteFactory(ref LowerContext ctx, IlInstruction insn)
    {
        if (!TryReadRawCall(ref ctx, insn, out var call) || !IsDynamicSiteFactory(call.Parent, call.Name) ||
            call.Signature.Header.IsInstance || call.Signature.ReturnType.Display == "void" || HasBinding(ref ctx, call))
            return null;
        for (int i = 0; i < call.Signature.ParameterTypes.Length; i++)
            if (!ctx.TryPop(insn, out _, out _)) return false;
        ctx.Push(StackType.Object, exactType: call.Signature.ReturnType);
        return true;
    }
}
