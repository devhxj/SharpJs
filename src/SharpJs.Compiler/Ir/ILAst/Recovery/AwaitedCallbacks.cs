using SharpJs.Compiler.Metadata;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>把同一闭包上只供立即等待的局部函数恢复成词法函数。先核对整个帧，再移除任务协议。</summary>
/// <remarks>只在独立的原生 async 入口执行。同步完成的正文必须在当前栈上返回或抛出，
/// 首步必定挂起的正文则保留原生异步调用和外层等待。任何保存任务或传出帧的路径都使投影失效。</remarks>
internal sealed class AwaitedCallbacks : LexicalFlowVisitor
{
    private readonly StructuredMethodIr function;
    private readonly LambdaFrame frame;
    private readonly Dictionary<IrInstanceCallTarget, (ILVariable Slot, ExpressionFactoryValue Body)> callbacks = [];

    private AwaitedCallbacks(StructuredMethodIr function, LambdaFrame frame) => (this.function, this.frame) = (function, frame);

    internal static bool Run(StructuredMethodIr function)
    {
        if (function is not { Suspension: StateMachineKind.Async, ManagedAsync: false, Method.ExceptionRegions.IsEmpty: true }
            || LambdaFrame.Open(function) is not { } frame) return false;
        var pass = new AwaitedCallbacks(function, frame);
        pass.Visit(function.Body, pass.Root);
        if (!frame.Commit(function)) return false;

        // 声明占用原来分配帧的位置。所有读写仍指向当前调用的同一份捕获，循环不会重新构造函数。
        var entry = (Operations)FlowSequence.First(function.Body!);
        int index = 0;
        foreach (var (slot, body) in pass.callbacks.Values)
        {
            function.Temporaries.Add(slot);
            function.Temporaries.AddRange(body.Locals);
            entry.Block.Statements.Insert(index++, new(slot, body, body.Origin));
        }
        return true;
    }

    protected override void Read(ILInstruction node, Scope scope)
    {
        if (node is ContainerValue or ExpressionFactoryValue) return;
        if (node is Instruction operation) frame.Observe(operation);
        foreach (var child in node.Children) Read(child, scope);
    }

    protected override void Visit(Flow? flow, Scope scope)
    {
        // 先登记对 GetResult 的替换。字段写入投影会把 [接收者, 右值] 改成 [右值]，
        // 其右值若直接来自 await，必须在子节点索引改变前完成替换。
        if (flow is Operations(var block)) ObserveCalls(block);
        base.Visit(flow, scope);
    }

    private void ObserveCalls(ILBlock block)
    {
        var stores = block.Statements;
        for (int i = 0; i + 1 < stores.Count; i++)
        {
            var acquire = stores[i];
            var wait = stores[i + 1];
            if (AwaitPattern.Match(acquire, wait, managed: false) is not { Input: Instruction
                { Operation: BoundCall { DispatchSlot: null, SpreadLast: false, CloneReturn: false,
                    Target: IrInstanceCallTarget { IsConstructorCall: false, ReceiverIsByRef: false,
                        ConstrainedNeedsBox: false, NativeReceiver: false } target },
                  Children: [var receiver, ..] } call } pattern || !frame.IsReceiver(receiver)) continue;
            ILInstruction? next = i + 2 < stores.Count ? stores[i + 2] : block.Exit.End is MethodReturn ? block.Exit : null;
            if (next == null || pattern.FindResult(next) is not { } result) continue;
            var type = result.Type;
            if (!callbacks.TryGetValue(target, out var local))
            {
                if (function.Bindings!.Lambdas.Awaited(target, frame, call.Origin) is not { } body) continue;
                local = (new(VariableKind.StackSlot, StackType.Object)
                    { DeclareAtStore = true, SnapshotReason = "local async callback" }, body);
                callbacks.Add(target, local);
            }
            if (local.Body.Parameters.Length + 1 != call.Children.Length || local.Body.Body.ResultType != type) continue;
            frame.ReplaceCall(() =>
            {
                var invocation = new Instruction(new BoundInvokeDelegate(local.Body.IsAsync ? StackType.Object : type,
                    local.Body.Parameters.Length, false), local.Body.IsAsync ? StackType.Object : type,
                    [new LdLoc(local.Slot, receiver.Origin), .. call.Children.AsSpan(1)], call.Origin);
                result.Snapshot(function, acquire, local.Body.IsAsync ? new NativeAwait(invocation, type, wait.Origin) : invocation);
                stores.Remove(wait);
                function.Rewrites++;
            });
        }
    }
}
