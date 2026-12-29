using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class JsRuntime
{
    // JS 的同步临界区只能跟踪重入深度。阻塞当前线程等待另一个线程 Pulse 无法保留该语义。
    private const string BlockingMonitor = "同步等待 Monitor.Pulse 需要 CLR 线程调度，不能阻塞 JavaScript 事件循环。";
    [Jazor(Op.Reject, "bool System.Threading.Monitor::Wait(object)", Note = BlockingMonitor)]
    [Jazor(Op.Reject, "bool System.Threading.Monitor::Wait(object, int32)", Note = BlockingMonitor)]
    [Jazor(Op.Reject, "bool System.Threading.Monitor::Wait(object, System.TimeSpan)", Note = BlockingMonitor)]
    [Jazor(Op.Reject, "bool System.Threading.Monitor::Wait(object, int32, bool)", Note = BlockingMonitor)]
    [Jazor(Op.Reject, "bool System.Threading.Monitor::Wait(object, System.TimeSpan, bool)", Note = BlockingMonitor)]
    private static extern bool BlockingMonitorWait(object target);

    [ESInline("ArrayBuffer.isView(__arg1)")]
    internal static extern bool IsTypedArray(object? value);

    [ESInline("__arg1")]
    internal static extern SharpJs.Web.Array<string> TypeNames(string[] values);

    [ESInline("new Map()")]
    internal static extern object NewMonitorTable();

    [ESInline("__arg1.get(__arg2)")]
    internal static extern object? LookupIdentity(object? table, string key);

    [ESInline("__arg1.set(__arg2, __arg3)")]
    internal static extern void RecordIdentity(object? table, string key, object value);

    [ESInline("__arg1.get(__arg2) | 0")]
    internal static extern int MonitorDepth(object? table, object? key);

    [ESInline("__arg1.set(__arg2, __arg3)")]
    internal static extern void SetMonitorDepth(object? table, object? key, int depth);

    [ESInline("__arg1.delete(__arg2)")]
    internal static extern void RemoveMonitor(object? table, object? key);

    [ESInline("__arg1.set(__arg2)")]
    internal static extern void WriteLockTaken(object? reference, bool taken);

    [ESInline("!!__arg1")]
    internal static extern object LiftBool(bool value);

    [ESInline("String(__arg1)")]
    internal static extern string ObjectText(object? value);
}
