using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>在单线程 JS 执行期间跟踪同一对象的可重入锁持有次数。</summary>
[SharpJs.Web.Chunk("bcl/MonitorModule.js")]
internal static partial class MonitorModule
{
    // 锁不能延长宿主对象、函数或装箱值的生命周期。字符串在 JS 中没有引用身份，
    // 其重入深度只能按值保存，最后一次 Exit 必须删除对应的键。
    private static WeakMap<object, int>? _references;
    private static Map<object, int>? _primitives;

    private static object Depths(object? key)
    {
        if (JsRuntime.IsNullish(key)) throw new ArgumentNullException("obj");
        if (MetadataModule.HasIdentity(key)) return _references ??= new WeakMap<object, int>();
        return _primitives ??= new Map<object, int>();
    }

    [Jazor(Op.Import, RuntimeOp.MonitorAcquire, "void System.Threading.Monitor::Enter(object)", DifferentialCase = "language:objects-members/MonitorProbe.cs")]
    public static void MonitorAcquire(object? key) => Acquire(Depths(key), key);

    private static void Acquire(object table, object? key) =>
        JsRuntime.SetMonitorDepth(table, key, JsRuntime.MonitorDepth(table, key) + 1);

    [Jazor(Op.Import, RuntimeOp.MonitorEnter, "void System.Threading.Monitor::Enter(object, bool&)", DifferentialCase = "language:objects-members/MonitorProbe.cs")]
    public static void MonitorEnter(object? key, object? taken)
    {
        if (JsRuntime.Truthy(RuntimeModule.Deref(taken))) throw new ArgumentException("lockTaken must be false.", "lockTaken");
        MonitorAcquire(key);
        JsRuntime.WriteLockTaken(taken, true);
    }

    [Jazor(Op.Import, RuntimeOp.MonitorExit, "void System.Threading.Monitor::Exit(object)", DifferentialCase = "language:objects-members/MonitorProbe.cs")]
    public static void MonitorExit(object? key) => Release(Depths(key), key);

    private static void Release(object table, object? key)
    {
        var depth = JsRuntime.MonitorDepth(table, key);
        if (depth == 0)
            throw new System.Threading.SynchronizationLockException(
                "Object synchronization method was called from an unsynchronized block of code.");
        if (depth == 1) JsRuntime.RemoveMonitor(table, key);
        else JsRuntime.SetMonitorDepth(table, key, depth - 1);
    }
}
