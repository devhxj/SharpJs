using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>在单线程 JS 执行期间跟踪同一对象的可重入锁持有次数。</summary>
[SharpJs.Web.ESModule("bcl/MonitorModule.js")]
internal static class MonitorModule
{
    // JS executes a synchronous critical section without a thread switch.
    // Recursion still matters, especially when an exception crosses a lock.
    private static object? _monitorDepths;

    [Jazor(Op.Import, RuntimeOp.MonitorAcquire, "void System.Threading.Monitor::Enter(object)", DifferentialCase = "language:objects-members/MonitorProbe.cs")]
    public static void MonitorAcquire(object? key)
    {
        if (JsRuntime.IsNullish(key)) throw new ArgumentNullException("obj");
        if (_monitorDepths is null) _monitorDepths = JsRuntime.NewMonitorTable();
        JsRuntime.SetMonitorDepth(_monitorDepths, key, JsRuntime.MonitorDepth(_monitorDepths, key) + 1);
    }

    [Jazor(Op.Import, RuntimeOp.MonitorEnter, "void System.Threading.Monitor::Enter(object, bool&)", DifferentialCase = "language:objects-members/MonitorProbe.cs")]
    public static void MonitorEnter(object? key, object? taken)
    {
        if (JsRuntime.Truthy(RuntimeModule.Deref(taken))) throw new ArgumentException("lockTaken must be false.", "lockTaken");
        MonitorAcquire(key);
        JsRuntime.WriteLockTaken(taken, true);
    }

    [Jazor(Op.Import, RuntimeOp.MonitorExit, "void System.Threading.Monitor::Exit(object)", DifferentialCase = "language:objects-members/MonitorProbe.cs")]
    public static void MonitorExit(object? key)
    {
        if (JsRuntime.IsNullish(key)) throw new ArgumentNullException("obj");
        var depth = _monitorDepths is null ? 0 : JsRuntime.MonitorDepth(_monitorDepths, key);
        if (depth == 0)
            throw JsRuntime.AsException(ExceptionModule.CreateException(
                JsRuntime.TypeNames(["System.Threading.SynchronizationLockException", "System.SystemException", "System.Exception", "System.Object"]),
                "Object synchronization method was called from an unsynchronized block of code.", null, null));
        if (depth == 1) JsRuntime.RemoveMonitor(_monitorDepths, key);
        else JsRuntime.SetMonitorDepth(_monitorDepths, key, depth - 1);
    }
}
