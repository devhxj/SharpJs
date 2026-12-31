using ICSharpCode.Decompiler.TypeSystem;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

/// <summary>按 MoveNext 的实际调用绑定恢复 await。类型相同的自定义等待器和被替换的框架成员
/// 不能仅凭 ILSpy 的 Await 节点取得内建任务的完成与异常协议。</summary>
internal sealed record TaskAwaitProtocol(BoundDispatchCall Acquire, BoundDispatchCall Completed, BoundDispatchCall Result)
{
    /// <remarks>ILSpy 移除的调用不在恢复树的原始范围内。用闭合方法身份与原站点逐项配对，
    /// 由 GetResult 保留值复制和栈表示。多余的手动等待、不同挂起协议和歧义均保留显式状态机。</remarks>
    internal static bool Bind(StateMachineBindings body, IrMethod moveNext, ILAstMethodResult original)
    {
        var awaits = body.Body.Function!.Descendants.OfType<IL.Await>().ToArray();
        if (awaits.All(step => StateMachineNativeShape.TaskYieldCall(step.Value) != null)) return true;

        List<(IMethod Method, BoundDispatchCall Binding)> calls = [];
        int suspensions = 0;
        foreach (var block in VerifiedMethodSemantics.Read(moveNext).Blocks)
        for (int i = 0; i < block.OperationCount; i++)
        {
            if (block.ProtocolAt(i) is not BoundDispatchCall call) continue;
            if (call.RuntimeOperation == RuntimeOp.AsyncBuilderAwait) suspensions++;
            if (call.RuntimeOperation is not (RuntimeOp.TaskGetAwaiter or RuntimeOp.AwaiterIsCompleted or
                RuntimeOp.AwaiterGetResult)) continue;
            if (call is not { Arity: 1, DispatchSlot: null } ||
                original.OriginalMembers.GetValueOrDefault(block.InstructionOffsetAt(i)) is not IMethod method)
                return false;
            calls.Add((method, call));
        }
        if (suspensions != awaits.Length || calls.Count != 3 * awaits.Length) return false;
        foreach (var step in awaits)
        {
            if (step.GetAwaiterMethod is not { } getter || step.GetResultMethod is not { } result ||
                Take(RuntimeOp.TaskGetAwaiter, getter) is not { } acquire ||
                Take(RuntimeOp.AwaiterIsCompleted, result) is not { } completed ||
                Take(RuntimeOp.AwaiterGetResult, result) is not { } read) return false;
            if (StateMachineNativeShape.TaskYieldCall(step.Value) == null)
                body.Awaits.Add(step, new(acquire, completed, read));
        }
        return true;

        BoundDispatchCall? Take(RuntimeOp operation, IMethod member)
        {
            int index = calls.FindIndex(pair => pair.Binding.RuntimeOperation == operation &&
                (operation == RuntimeOp.AwaiterIsCompleted
                    ? member.DeclaringType!.Equals(pair.Method.DeclaringType)
                    : member.Equals(pair.Method)));
            if (index < 0) return null;
            var call = calls[index].Binding;
            calls.RemoveAt(index);
            return call;
        }
    }
}
