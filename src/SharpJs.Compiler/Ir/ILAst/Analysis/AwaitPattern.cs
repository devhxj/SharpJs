namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>识别验证过的等待器、条件挂起与唯一结果读取。普通 await 和异步游标共用这份证明。</summary>
/// <remarks>三个读点分别是完成测试、挂起载体和 GetResult。真实取址、额外使用或自定义分派
/// 都会使证明失效。托管生成器交出等待器，原生 async 只交出其中的 Promise。</remarks>
internal readonly record struct AwaitPattern(ILVariable Awaiter, ILInstruction Input)
{
    /// <summary>若正文仅在入口无条件挂起一次，后续执行不需要生成器。保留初始挂起点供局部函数投影。</summary>
    /// <remarks>首步之前不能有可能抛出或写入的操作。上下文调度可同步调用 Post，
    /// 此时仍由生成器在捕获的环境中发起和恢复等待。</remarks>
    internal static void ExtractInitialYield(StructuredMethodIr function)
    {
        if (function is not { ManagedAsync: true, Bindings.Runtime.RequiresContext: false, Body: { } body } ||
            FlowSequence.First(body) is not MethodStructurer.Operations { Block.Statements:
                [{ Variable: null, Value: Instruction { Operation: BoundSuspend(SuspensionPoint.Yield),
                    Children: [Instruction { Children: [] } tick] } pause }, ..] stores } ||
            Operation(tick) != RuntimeOp.TaskYield ||
            SemanticHelper.Any(body, node => node is Instruction { Operation: BoundSuspend } && node != pause)) return;
        stores.RemoveAt(0);
        function.InitialYield = pause;
        function.Rewrites++;
    }

    internal static AwaitPattern? Match(StLoc acquire, StLoc wait, bool managed)
    {
        if (acquire is not { Variable: { IsSingleDefinition: true, LoadCount: 3 } awaiter,
                Value: Instruction { Children: [var input] } call } ||
            Operation(call) != RuntimeOp.TaskGetAwaiter ||
            wait is not { Variable: null, Value: Instruction { Operation: BoundSuspend(SuspensionPoint.Task),
                Children: [var test, var carrier] } } ||
            !Reads(test, RuntimeOp.AwaiterIsCompleted, awaiter) ||
            !(managed ? IsLoad(carrier, awaiter) : Reads(carrier, RuntimeOp.AwaiterPromise, awaiter)))
            return null;
        return new(awaiter, input);
    }

    internal bool IsResult(ILInstruction value) => Reads(value, RuntimeOp.AwaiterGetResult, Awaiter);

    internal ILInstruction Source(out ILInstruction? option)
    {
        option = null;
        if (Input is not Instruction { Children: [var source, var capture] } call ||
            Operation(call) is not (RuntimeOp.TaskConfigureAwait or RuntimeOp.ValueTaskConfigureAwait)) return Input;
        option = capture;
        return source;
    }

    /// <summary>保持原调用处的求值时机。只有普通内联能证明可重排时，才把取值移到 GetResult 的位置。</summary>
    internal readonly record struct Result(ILInstruction Parent, int Index, StackType Type)
    {
        internal void Use(ILVariable value) => Parent.Children[Index] = new LdLoc(value, Parent.Children[Index].Origin);

        internal ILVariable Snapshot(StructuredMethodIr function, StLoc acquire, ILInstruction value)
        {
            var slot = new ILVariable(VariableKind.StackSlot, Type)
                { DeclareAtStore = acquire.Variable!.DeclareAtStore, SnapshotReason = "await result" };
            function.Temporaries.Add(slot);
            acquire.Variable = slot;
            acquire.Children[0] = value;
            Use(slot);
            return slot;
        }
    }

    /// <summary>返回唯一 GetResult 在消费表达式中的位置。不能把读取移入独立的函数或控制流区域。</summary>
    internal Result? FindResult(ILInstruction parent)
    {
        if (parent is ContainerValue or ExpressionFactoryValue) return null;
        for (int i = 0; i < parent.Children.Length; i++)
        {
            var child = parent.Children[i];
            if (IsResult(child) && child.ResultType is { } type) return new(parent, i, type);
            if (FindResult(child) is { } nested) return nested;
        }
        return null;
    }

    private static bool Reads(ILInstruction value, RuntimeOp op, ILVariable receiver) =>
        value is Instruction { Children: [var argument] } call && Operation(call) == op && IsLoad(argument, receiver);

    private static bool IsLoad(ILInstruction value, ILVariable receiver) =>
        value is LdLoc { IsAddress: false } load && load.Variable == receiver;

    internal static RuntimeOp? Operation(Instruction call)
    {
        if (call.Operation is not BoundDispatchCall { DispatchSlot: null, SlotArity: 0, CloneReturn: false } op)
            return null;
        if (op is BoundRuntimeCall { TaskType: null }) return op.RuntimeOperation;
        if (op is not BoundCall { SpreadLast: false,
                Target: IrBoundCallTarget { Binding.SelfHosted.IsBuiltIn: true } target }) return null;
        // 立即等待只读取完成记录中的 CIL 值。临时 Promise 上的标量转换没有其他观察者，
        // 例如 char 在真正导出时才转成字符串。涉及对象、数组或枚举表时保留投影。
        return target.ValueProjection == null ||
            op.RuntimeOperation == RuntimeOp.TaskFromResult && !target.ValueProjection.ProjectsArrayElement
            ? op.RuntimeOperation : null;
    }
}
