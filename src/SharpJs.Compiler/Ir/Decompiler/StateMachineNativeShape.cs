using ICSharpCode.Decompiler.TypeSystem;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

/// <summary>核对原生挂起点的等待表达式及其临时变量。</summary>
internal static class StateMachineNativeShape
{
    /// <summary>沿单次写入追溯 Yield 调用。按变量身份拒绝循环定义，允许任意层无副作用的包装。</summary>
    internal static IL.Call? TaskYieldCall(IL.ILInstruction value)
    {
        HashSet<IL.ILVariable>? seen = null;
        while (true)
        {
            while (value is IL.AddressOf address) value = address.Value;
            if (value is IL.Conv conv)
            {
                value = conv.Argument;
                continue;
            }
            IL.ILVariable? variable = value switch
            {
                IL.LdLoca loadAddress => loadAddress.Variable,
                IL.LdLoc load => load.Variable,
                _ => null
            };
            if (variable is { StoreCount: 1 } &&
                variable.StoreInstructions.OfType<IL.StLoc>().SingleOrDefault() is { } store)
            {
                if (!(seen ??= new(ReferenceEqualityComparer.Instance)).Add(variable)) return null;
                value = store.Value;
                continue;
            }
            break;
        }
        return value is IL.Call { Method.Name: nameof(Task.Yield), Arguments.Count: 0 } call &&
            call.Method.DeclaringType?.IsKnownType(KnownTypeCode.Task) == true ? call : null;
    }

    /// <summary>恢复前后都可能有一个可取址的 awaitable 临时量。只有唯一消费者就是这个
    /// 已验证的 await 时才消去写入。其他读取必须保留产生 awaitable 的调用。</summary>
    internal static bool IsYieldTemporary(IL.StLoc store)
    {
        if (store.Value is not IL.Call call || store.Variable.LoadCount + store.Variable.AddressCount != 1)
            return false;
        var use = store.Variable.AddressInstructions.FirstOrDefault() as IL.ILInstruction ??
            store.Variable.LoadInstructions.FirstOrDefault() as IL.ILInstruction;
        return use?.Ancestors.OfType<IL.Await>().FirstOrDefault() is { } step && TaskYieldCall(step.Value) == call;
    }
}
