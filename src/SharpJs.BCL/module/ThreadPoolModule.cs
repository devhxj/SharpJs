using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>明确提交给线程池的工作项由宿主的 Worker 队列执行。Promise 延续继续在原事件循环调度。</summary>
[Jazor(Op.Allowed, "System.Threading.ThreadPool")]
[SharpJs.Web.Chunk("bcl/ThreadPoolModule.js")]
internal static class ThreadPoolModule
{
    [Jazor(Op.Import, "bool System.Threading.ThreadPool::QueueUserWorkItem(System.Threading.WaitCallback)", DifferentialCase = WorkerModule.Probe)]
    public static bool Queue(object? callBack) => QueueState(callBack, null);

    [Jazor(Op.Import, "bool System.Threading.ThreadPool::QueueUserWorkItem(System.Threading.WaitCallback, object)", DifferentialCase = WorkerModule.Probe)]
    public static bool QueueState(object? callBack, object? state) => QueueTyped(callBack, state, false);

    [Jazor(Op.Import, "bool System.Threading.ThreadPool::UnsafeQueueUserWorkItem(System.Threading.WaitCallback, object)", DifferentialCase = WorkerModule.Probe)]
    public static bool UnsafeQueueState(object? callBack, object? state) => UnsafeQueueTyped(callBack, state, false);

    [Jazor(Op.Import, "generic<1> bool System.Threading.ThreadPool::QueueUserWorkItem(System.Action<T>, T, bool)", DifferentialCase = WorkerModule.Probe)]
    public static bool QueueTyped(object? callBack, object? state, bool preferLocal)
    {
        WorkerModule.Dispatch(null, callBack, state, true, preferLocal);
        return true;
    }

    [Jazor(Op.Import, "generic<1> bool System.Threading.ThreadPool::UnsafeQueueUserWorkItem(System.Action<T>, T, bool)", DifferentialCase = WorkerModule.Probe)]
    public static bool UnsafeQueueTyped(object? callBack, object? state, bool preferLocal)
    {
        WorkerModule.Dispatch(null, callBack, state, false, preferLocal);
        return true;
    }
}
