using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class JsRuntime
{
    [Snippet("ArrayBuffer.isView(__arg1) && !(__arg1 instanceof DataView)")]
    internal static extern bool IsTypedArray(object? value);


    // 两类表都用传入的键本身。宿主 object 形参可能解箱，会合并两个独立的箱。
    [Snippet("__arg1.get(__arg2) | 0")]
    internal static extern int MonitorDepth(object? table, object? key);

    [Snippet("__arg1.set(__arg2, __arg3)")]
    internal static extern void SetMonitorDepth(object? table, object? key, int depth);

    [Snippet("__arg1.delete(__arg2)")]
    internal static extern void RemoveMonitor(object? table, object? key);

    [Snippet("__arg1.set(__arg2)")]
    internal static extern void WriteLockTaken(object? reference, bool taken);

    [Snippet("!!__arg1")]
    internal static extern object LiftBool(bool value);

    [Snippet("String(__arg1)")]
    internal static extern string ObjectText(object? value);
}
