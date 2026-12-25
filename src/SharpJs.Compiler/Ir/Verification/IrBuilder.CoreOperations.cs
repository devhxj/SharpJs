using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    /// <summary>解析需要保留栈表示的运行时调用。显式成员绑定和宿主操作已在调用方处理。</summary>
    private static bool? CoreOperation(ref LowerContext ctx, IlInstruction instruction, string signature,
        MethodSignature<TypeInfo> method, bool virtualCall)
    {
        if (!WhiteList.Runtime.CilCalls.TryGetValue(signature, out var call) || !call.RawStack) return null;
        var op = call.Operation;
        // Object.ToString 的非虚调用要保留基实现，constrained. 的值还需要按实际类型分派。
        if (op == RuntimeOp.ObjectString && (!virtualCall || ctx.ConstrainedType != null)) return null;
        if (!TryPopArgs(ref ctx, instruction, ArgumentCount(method), out var slots)) return false;
        StackType? result = method.ReturnType.Display == "void" ? null :
            op == RuntimeOp.RuntimeTypeToken ? StackType.ValueType : StackTypeOf(method.ReturnType);
        ctx.Ops.Add(new IrRuntimeCall(result.HasValue ? ctx.Push(result.Value, exactType: method.ReturnType) : null,
            result, op, [.. slots]));
        return true;
    }
}
