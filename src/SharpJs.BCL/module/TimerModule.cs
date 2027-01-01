using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>用宿主单次定时器调度 Timer。每次唤醒后重新读取期限，以免长延迟在 32 位宿主上变成一次立即调用。</summary>
[Jazor(Op.Allowed, "System.Threading.Timer")]
[Chunk("bcl/TimerModule.js")]
internal static class TimerModule
{
    private const string Probe = "Scheduling.Timers";
    private const long MaxTimeout = uint.MaxValue - 1L;

    internal sealed class Registration : IDisposable
    {
        internal object? Callback;
        internal object? State;
        internal object? Pending;
        internal long Period;
        internal long Deadline;

        internal void Stop()
        {
            if (Pending != null) JsRuntime.ClearTimeout(Pending);
            Pending = null;
        }

        public void Dispose()
        {
            Stop();
            Callback = State = null;
        }

        internal unsafe void Schedule(long delay)
        {
            int chunk = delay > int.MaxValue ? int.MaxValue : (int)delay;
            var resume = JsRuntime.BindReceiver(JsRuntime.Function<Registration>(&Wake), this);
            Pending = JsRuntime.SetTimeoutId(resume, chunk);
        }
    }

    private static void Wake(Registration timer, object? ignored)
    {
        timer.Pending = null;
        var callback = timer.Callback;
        if (callback == null) return;
        long now = Environment.TickCount64;
        if (timer.Deadline > now)
        {
            timer.Schedule(timer.Deadline - now);
            return;
        }
        // 先安排下一次，使回调里的 Change 或 Dispose 可以撤销它。过期的周期不积压。
        if (timer.Period > 0)
        {
            timer.Deadline += timer.Period;
            if (timer.Deadline <= now) timer.Deadline = now + 1;
            timer.Schedule(timer.Deadline - now);
        }
        JsRuntime.Invoke1(callback, timer.State);
    }

    [Jazor(Op.Import, "instance void System.Threading.Timer::.ctor(System.Threading.TimerCallback, object, int32, int32)",
        Context = ImportContext.ResultType, DifferentialCase = Probe)]
    public static Registration CreateMilliseconds(object? callback, object? state, int dueTime, int period, string types) =>
        Create(callback, state, dueTime, period, types);

    [Jazor(Op.Import, "instance void System.Threading.Timer::.ctor(System.Threading.TimerCallback, object, int64, int64)",
        Context = ImportContext.ResultType, DifferentialCase = Probe)]
    public static Registration Create(object? callback, object? state, long dueTime, long period, string types)
    {
        if (callback == null) throw new ArgumentNullException("callback");
        var timer = new Registration
        {
            Callback = ContextModule.CaptureCallback(callback, CallbackDispatch.Default),
            State = state
        };
        MetadataModule.TagResult(timer, types);
        Change(timer, dueTime, period);
        return timer;
    }

    [Jazor(Op.Import, "instance void System.Threading.Timer::.ctor(System.Threading.TimerCallback, object, System.TimeSpan, System.TimeSpan)",
        Context = ImportContext.ResultType, DifferentialCase = Probe)]
    public static Registration CreateInterval(object? callback, object? state, TimeSpan dueTime, TimeSpan period, string types) =>
        Create(callback, state, dueTime.Ticks / TimeSpan.TicksPerMillisecond, period.Ticks / TimeSpan.TicksPerMillisecond, types);

    [Jazor(Op.Import, "instance bool System.Threading.Timer::Change(int32, int32)", DifferentialCase = Probe)]
    public static bool ChangeMilliseconds(Registration timer, int dueTime, int period) => Change(timer, dueTime, period);

    [Jazor(Op.Import, "instance bool System.Threading.Timer::Change(int64, int64)", DifferentialCase = Probe)]
    public static bool Change(Registration timer, long dueTime, long period)
    {
        if (dueTime < -1 || dueTime > MaxTimeout) throw new ArgumentOutOfRangeException("dueTime");
        if (period < -1 || period > MaxTimeout) throw new ArgumentOutOfRangeException("period");
        if (timer.Callback == null) return false;
        timer.Stop();
        timer.Period = period;
        if (dueTime >= 0)
        {
            timer.Deadline = Environment.TickCount64 + dueTime;
            timer.Schedule(dueTime);
        }
        return true;
    }

    [Jazor(Op.Import, "instance bool System.Threading.Timer::Change(System.TimeSpan, System.TimeSpan)", DifferentialCase = Probe)]
    public static bool ChangeInterval(Registration timer, TimeSpan dueTime, TimeSpan period) =>
        Change(timer, dueTime.Ticks / TimeSpan.TicksPerMillisecond, period.Ticks / TimeSpan.TicksPerMillisecond);

    [Jazor(Op.Import, "instance void System.Threading.Timer::Dispose()", DifferentialCase = Probe)]
    public static void Dispose(Registration timer) => timer.Dispose();
}
