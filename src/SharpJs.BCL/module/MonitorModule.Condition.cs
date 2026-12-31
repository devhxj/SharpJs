using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class MonitorModule
{
    [Jazor(Op.Import, "bool System.Threading.Monitor::Wait(object)", DifferentialCase = ThreadModule.Probe)]
    public static bool WaitForever(object? key) => Wait(key, -1);

    [Jazor(Op.Import, "bool System.Threading.Monitor::Wait(object, System.TimeSpan)", DifferentialCase = ThreadModule.Probe)]
    public static bool WaitInterval(object? key, TimeSpan timeout) => Wait(key, ThreadModule.Milliseconds(timeout));

    // .NET 的 exitContext 参数针对旧同步域，当前运行时没有这样的域。它和 await 捕获的上下文无关。
    [Jazor(Op.Import, "bool System.Threading.Monitor::Wait(object, int32, bool)", DifferentialCase = ThreadModule.Probe)]
    public static bool WaitDomain(object? key, int millisecondsTimeout, bool exitContext) => Wait(key, millisecondsTimeout);

    [Jazor(Op.Import, "bool System.Threading.Monitor::Wait(object, System.TimeSpan, bool)", DifferentialCase = ThreadModule.Probe)]
    public static bool WaitIntervalDomain(object? key, TimeSpan timeout, bool exitContext) => WaitInterval(key, timeout);

    /// <summary>即使超时为零，Wait 仍需先释放再重新取得整层递归锁，主线程无法保证该操作不阻塞。</summary>
    [Jazor(Op.Import, "bool System.Threading.Monitor::Wait(object, int32)", DifferentialCase = ThreadModule.Probe)]
    public static unsafe bool Wait(object? key, int millisecondsTimeout)
    {
        if (JsRuntime.IsNullish(key)) throw new ArgumentNullException("obj");
        if (millisecondsTimeout < -1) throw new ArgumentOutOfRangeException("millisecondsTimeout");
        RequireOwnership(IsEntered(key));
        var host = ThreadingRuntime.Current;
        int slot = JsRuntime.MonitorId(host, key);
        if (slot < 0 || !host!.CanBlock)
            throw new NotSupportedException("Monitor.Wait requires a shared monitor in a Worker.");
        // WASM 先重新取得原有递归深度，再把取消交给托管 catch / finally。
        return JsRuntime.WaitMonitor(host, slot, millisecondsTimeout, JsRuntime.Function(&Canceled));
    }

    // 仅在取消时构造异常，宿主按对象身份识别未捕获的等待取消。
    private static object Canceled(object? ignored) => new OperationCanceledException();

    [Jazor(Op.Import, "void System.Threading.Monitor::Pulse(object)", DifferentialCase = ThreadModule.Probe)]
    public static void Pulse(object? key) => Signal(key, false);

    [Jazor(Op.Import, "void System.Threading.Monitor::PulseAll(object)", DifferentialCase = ThreadModule.Probe)]
    public static void PulseAll(object? key) => Signal(key, true);

    private static void Signal(object? key, bool all)
    {
        RequireOwnership(IsEntered(key));
        var host = ThreadingRuntime.Current;
        int slot = JsRuntime.MonitorId(host, key);
        // 尚未发布的本地对象没有跨 Worker 的等待者。Pulse 不积累信号。
        if (slot >= 0) JsRuntime.PulseMonitor(host!, slot, all);
    }
}
