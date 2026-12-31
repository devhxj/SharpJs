namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>识别验证过的等待器、条件挂起与唯一结果读取。普通 await 和异步游标共用这份证明。</summary>
/// <remarks>三个读点分别是完成测试、挂起载体和 GetResult。真实取址、额外使用或自定义分派
/// 都会使证明失效。托管生成器交出等待器，原生 async 只交出其中的 Promise。</remarks>
internal readonly record struct AwaitPattern(ILVariable Awaiter, ILInstruction Input)
{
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
