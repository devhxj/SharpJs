using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>线程宿主 ABI 的私有部分。槽身份由宿主核实，业务属性不能把普通对象变成共享锁。</summary>
internal static partial class JsRuntime
{
    [Snippet("__arg1?.monitorId(__arg2) ?? -1")]
    internal static extern int MonitorId(ThreadingRuntime? host, object? key);

    [Snippet("__arg1.enter(__arg2, __arg3)")]
    internal static extern bool EnterMonitor(ThreadingRuntime host, int slot, int timeout);

    [Snippet("__arg1.exit(__arg2)")]
    internal static extern void ExitMonitor(ThreadingRuntime host, int slot);

    [Snippet("__arg1.owns(__arg2)")]
    internal static extern bool OwnsMonitor(ThreadingRuntime host, int slot);

    [Snippet("__arg1.wait(__arg2, __arg3, __arg4)")]
    internal static extern bool WaitMonitor(ThreadingRuntime host, int slot, int timeout, object canceled);

    [Snippet("__arg1.pulse(__arg2, __arg3)")]
    internal static extern void PulseMonitor(ThreadingRuntime host, int slot, bool all);

    // 地址在最终读写时解析。绑定字段时对象可能还未发布，数组切片也可能含有非零偏移。
    [Snippet("__arg1?.address(__arg2) ?? null")]
    internal static extern object? SharedAddress(ThreadingRuntime? host, object? cell);

    [Snippet("__arg1.read()")]
    internal static extern T AtomicRead<T>(object address);

    [Snippet("__arg1.add(__arg2)")]
    internal static extern int AtomicAdd(object address, int delta);

    [Snippet("__arg1.add(__arg2)")]
    internal static extern long AtomicAdd(object address, long delta);

    [Snippet("__arg1.exchange(__arg2)")]
    internal static extern object? AtomicExchange(object address, object? value);

    [Snippet("__arg1.compareExchange(__arg2, __arg3)")]
    internal static extern T AtomicCompareExchange<T>(object address, T value, T expected);

    [Snippet("__arg1.fieldReference(__arg2, __arg3, __arg4, __arg5)")]
    internal static extern object? FieldReference(ThreadingRuntime host, object receiver, string name, object create, bool indirect);

    [Snippet("__arg1.vector(__arg2)")]
    internal static extern object WorkerVector(ThreadingRuntime host, object ctor);

    // ESM 只求值一次。声明表按 URL 生存，线程宿主卸载后不持有其共享内存和队列。
    [Snippet("(globalThis[Symbol.for('SharpJs.Threading.Modules.v3')] ??= new Map()).set(__arg1, __arg2)")]
    internal static extern void RegisterWorkers(string url, WorkerDeclarations declarations);

    [Snippet("__arg1.register(__arg2, __arg3)")]
    internal static extern void RegisterStatics(ThreadingRuntime host, string url, WorkerDeclarations declarations);

    [Snippet("__arg1.initialize(__arg2, __arg3, __arg4)")]
    internal static extern void InitializeShared(ThreadingRuntime host, string url, string type, object body);

    [Snippet("__arg1.prepare()")]
    internal static extern object PrepareThread(ThreadingRuntime host);

    [Snippet("__arg1.dispatch(__arg2, __arg3, __arg4, __arg5, __arg6, __arg7)")]
    internal static extern object DispatchWorker(ThreadingRuntime host, object? prepared, DelegateBinding entry,
        string type, object? argument, object? context, bool preferLocal);

    [Snippet("__arg1.join(__arg2)")]
    internal static extern bool JoinThread(object handle, int timeout);
}
