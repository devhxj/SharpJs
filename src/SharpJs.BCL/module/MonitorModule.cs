using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>按锁对象的真实身份选择本地重入计数或共享 Monitor。首次发布前持有的锁需要转移重入深度。</summary>
[SharpJs.Web.Chunk("bcl/MonitorModule.js")]
internal static partial class MonitorModule
{
    // 锁不能延长宿主对象、函数或装箱值的生命周期。字符串在 JS 中没有引用身份，
    // 其重入深度只能按值保存，最后一次 Exit 必须删除对应的键。
    private static WeakMap<object, int>? _references;
    private static Map<object, int>? _primitives;

    /// <summary>发布事务先查询持锁深度，成功建立同深度的共享锁之后才可清除本地记录。</summary>
    internal static object? PublishingDepth(object? key, object? commit)
    {
        if (_references == null) return JsRuntime.ToI32Object(0);
        int depth = JsRuntime.MonitorDepth(_references, key);
        if (depth > 0 && JsRuntime.Truthy(commit)) JsRuntime.RemoveMonitor(_references, key);
        return JsRuntime.ToI32Object(depth);
    }

    private static object Depths(object? key)
    {
        if (JsRuntime.IsNullish(key)) throw new ArgumentNullException("obj");
        if (MetadataModule.HasIdentity(key)) return _references ??= new WeakMap<object, int>();
        return _primitives ??= new Map<object, int>();
    }

    [Jazor(Op.Import, RuntimeOp.MonitorAcquire, "void System.Threading.Monitor::Enter(object)", DifferentialCase = "language:objects-members/MonitorProbe.cs")]
    public static void MonitorAcquire(object? key) => TryEnter(key, -1);

    [Jazor(Op.Import, "bool System.Threading.Monitor::TryEnter(object)", DifferentialCase = ThreadModule.Probe)]
    public static bool TryEnterNow(object? key) => TryEnter(key, 0);

    [Jazor(Op.Import, "bool System.Threading.Monitor::TryEnter(object, System.TimeSpan)", DifferentialCase = ThreadModule.Probe)]
    public static bool TryEnterInterval(object? key, TimeSpan timeout) => TryEnter(key, ThreadModule.Milliseconds(timeout));

    [Jazor(Op.Import, "bool System.Threading.Monitor::TryEnter(object, int32)", DifferentialCase = ThreadModule.Probe)]
    public static bool TryEnter(object? key, int millisecondsTimeout)
    {
        if (millisecondsTimeout < -1) throw new ArgumentOutOfRangeException("millisecondsTimeout");
        var host = ThreadingRuntime.Current;
        int slot = JsRuntime.MonitorId(host, key);
        if (slot < 0)
        {
            Acquire(Depths(key), key);
            return true;
        }
        // 主线程允许无竞争进入和重入。若需等待，不能假装已取得锁或在事件循环上阻塞。
        if (host!.CanBlock || millisecondsTimeout == 0) return JsRuntime.EnterMonitor(host, slot, millisecondsTimeout);
        if (JsRuntime.EnterMonitor(host, slot, 0)) return true;
        throw new NotSupportedException("A contended monitor cannot block the main event loop.");
    }

    private static void Acquire(object table, object? key) =>
        JsRuntime.SetMonitorDepth(table, key, JsRuntime.MonitorDepth(table, key) + 1);

    [Jazor(Op.Import, RuntimeOp.MonitorEnter, "void System.Threading.Monitor::Enter(object, bool&)", DifferentialCase = "language:objects-members/MonitorProbe.cs")]
    public static void MonitorEnter(object? key, object? taken) => TryEnterTaken(key, -1, taken);

    [Jazor(Op.Import, "void System.Threading.Monitor::TryEnter(object, bool&)", DifferentialCase = ThreadModule.Probe)]
    public static void TryEnterNowTaken(object? key, object? taken) => TryEnterTaken(key, 0, taken);

    [Jazor(Op.Import, "void System.Threading.Monitor::TryEnter(object, System.TimeSpan, bool&)", DifferentialCase = ThreadModule.Probe)]
    public static void TryEnterIntervalTaken(object? key, TimeSpan timeout, object? taken) =>
        TryEnterTaken(key, ThreadModule.Milliseconds(timeout), taken);

    [Jazor(Op.Import, "void System.Threading.Monitor::TryEnter(object, int32, bool&)", DifferentialCase = ThreadModule.Probe)]
    public static void TryEnterTaken(object? key, int millisecondsTimeout, object? taken)
    {
        // 调用方的 finally 依赖这个标志。参数错误或等待失败时不能改写原值。
        if (JsRuntime.Truthy(RuntimeModule.Deref(taken))) throw new ArgumentException("lockTaken must be false.", "lockTaken");
        if (TryEnter(key, millisecondsTimeout)) JsRuntime.WriteLockTaken(taken, true);
    }

    [Jazor(Op.Import, RuntimeOp.MonitorExit, "void System.Threading.Monitor::Exit(object)", DifferentialCase = "language:objects-members/MonitorProbe.cs")]
    public static void MonitorExit(object? key)
    {
        var host = ThreadingRuntime.Current;
        int slot = JsRuntime.MonitorId(host, key);
        if (slot < 0) Release(Depths(key), key);
        else
        {
            RequireOwnership(JsRuntime.OwnsMonitor(host!, slot));
            JsRuntime.ExitMonitor(host!, slot);
        }
    }

    [Jazor(Op.Import, "bool System.Threading.Monitor::IsEntered(object)", DifferentialCase = ThreadModule.Probe)]
    public static bool IsEntered(object? key)
    {
        var host = ThreadingRuntime.Current;
        int slot = JsRuntime.MonitorId(host, key);
        return slot < 0 ? JsRuntime.MonitorDepth(Depths(key), key) != 0 : JsRuntime.OwnsMonitor(host!, slot);
    }

    private static void RequireOwnership(bool owned)
    {
        if (!owned) throw new System.Threading.SynchronizationLockException(
            "Object synchronization method was called from an unsynchronized block of code.");
    }

    private static void Release(object table, object? key)
    {
        var depth = JsRuntime.MonitorDepth(table, key);
        RequireOwnership(depth != 0);
        if (depth == 1) JsRuntime.RemoveMonitor(table, key);
        else JsRuntime.SetMonitorDepth(table, key, depth - 1);
    }
}
