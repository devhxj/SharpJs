using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

internal static partial class TaskModule
{
    // 不能阻塞 JS 事件循环来让另一个 continuation 完成。只在模块闭包内预检这些调用。
    // ValueTask<TResult>.Result 有自己的已完成状态读取协议，不属于这里的同步等待。
    private const string BlockingWait = "blocking-over-async is not supported in JS runtimes";

    [Jazor(Op.Reject, "bool System.Threading.Tasks.Task::WaitAll(System.Threading.Tasks.Task[], System.TimeSpan)",
        RejectScope = RejectScope.Module, Note = BlockingWait)]
    [Jazor(Op.Reject, "bool System.Threading.Tasks.Task::WaitAll(System.Threading.Tasks.Task[], int32)",
        RejectScope = RejectScope.Module, Note = BlockingWait)]
    [Jazor(Op.Reject, "bool System.Threading.Tasks.Task::WaitAll(System.Threading.Tasks.Task[], int32, System.Threading.CancellationToken)",
        RejectScope = RejectScope.Module, Note = BlockingWait)]
    [Jazor(Op.Reject, "instance TResult System.Threading.Tasks.Task<TResult>::get_Result()",
        RejectScope = RejectScope.Module, Note = BlockingWait)]
    [Jazor(Op.Reject, "instance bool System.Threading.Tasks.Task::Wait(System.TimeSpan)",
        RejectScope = RejectScope.Module, Note = BlockingWait)]
    [Jazor(Op.Reject, "instance bool System.Threading.Tasks.Task::Wait(System.TimeSpan, System.Threading.CancellationToken)",
        RejectScope = RejectScope.Module, Note = BlockingWait)]
    [Jazor(Op.Reject, "instance bool System.Threading.Tasks.Task::Wait(int32)",
        RejectScope = RejectScope.Module, Note = BlockingWait)]
    [Jazor(Op.Reject, "instance bool System.Threading.Tasks.Task::Wait(int32, System.Threading.CancellationToken)",
        RejectScope = RejectScope.Module, Note = BlockingWait)]
    [Jazor(Op.Reject, "instance void System.Threading.Tasks.Task::Wait()",
        RejectScope = RejectScope.Module, Note = BlockingWait)]
    [Jazor(Op.Reject, "instance void System.Threading.Tasks.Task::Wait(System.Threading.CancellationToken)",
        RejectScope = RejectScope.Module, Note = BlockingWait)]
    [Jazor(Op.Reject, "int32 System.Threading.Tasks.Task::WaitAny(System.Threading.Tasks.Task[])",
        RejectScope = RejectScope.Module, Note = BlockingWait)]
    [Jazor(Op.Reject, "int32 System.Threading.Tasks.Task::WaitAny(System.Threading.Tasks.Task[], System.Threading.CancellationToken)",
        RejectScope = RejectScope.Module, Note = BlockingWait)]
    [Jazor(Op.Reject, "int32 System.Threading.Tasks.Task::WaitAny(System.Threading.Tasks.Task[], System.TimeSpan)",
        RejectScope = RejectScope.Module, Note = BlockingWait)]
    [Jazor(Op.Reject, "int32 System.Threading.Tasks.Task::WaitAny(System.Threading.Tasks.Task[], int32)",
        RejectScope = RejectScope.Module, Note = BlockingWait)]
    [Jazor(Op.Reject, "int32 System.Threading.Tasks.Task::WaitAny(System.Threading.Tasks.Task[], int32, System.Threading.CancellationToken)",
        RejectScope = RejectScope.Module, Note = BlockingWait)]
    [Jazor(Op.Reject, "void System.Threading.Tasks.Task::WaitAll(System.Collections.Generic.IEnumerable<System.Threading.Tasks.Task>, System.Threading.CancellationToken)",
        RejectScope = RejectScope.Module, Note = BlockingWait)]
    [Jazor(Op.Reject, "void System.Threading.Tasks.Task::WaitAll(System.ReadOnlySpan<System.Threading.Tasks.Task>)",
        RejectScope = RejectScope.Module, Note = BlockingWait)]
    [Jazor(Op.Reject, "void System.Threading.Tasks.Task::WaitAll(System.Threading.Tasks.Task[])",
        RejectScope = RejectScope.Module, Note = BlockingWait)]
    [Jazor(Op.Reject, "void System.Threading.Tasks.Task::WaitAll(System.Threading.Tasks.Task[], System.Threading.CancellationToken)",
        RejectScope = RejectScope.Module, Note = BlockingWait)]
    private static void RejectBlockingWait() { }
}
