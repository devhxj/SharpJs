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

    // 托管地址复用 ldelema / Span 的底层视图与绝对下标。宿主只接受共享数据区内的 Int32 槽。
    [Snippet("__arg1?.wordIndex(__arg2?.$arr, __arg2?.$index) ?? -1")]
    internal static extern int SharedIndex(ThreadingRuntime? host, object? cell);

    [Snippet("__arg1.read(__arg2)")]
    internal static extern int AtomicRead(ThreadingRuntime host, int index);

    [Snippet("__arg1.add(__arg2, __arg3)")]
    internal static extern int AtomicAdd(ThreadingRuntime host, int index, int delta);

    [Snippet("__arg1.exchange(__arg2, __arg3)")]
    internal static extern object AtomicExchange(ThreadingRuntime host, int index, object? value);

    [Snippet("__arg1.compareExchange(__arg2, __arg3, __arg4)")]
    internal static extern object AtomicCompareExchange(ThreadingRuntime host, int index, object? value, object? expected);

    [Snippet("__arg1.prepare()")]
    internal static extern object PrepareThread(ThreadingRuntime host);

    [Snippet("__arg1.accepts(__arg2)")]
    internal static extern bool AcceptsThreadEntry(object prepared, object? fn);

    [Snippet("__arg1.start(__arg2, __arg3)")]
    internal static extern object StartThread(object prepared, object fn, object? argument);

    [Snippet("__arg1.join(__arg2)")]
    internal static extern bool JoinThread(object handle, int timeout);
}
