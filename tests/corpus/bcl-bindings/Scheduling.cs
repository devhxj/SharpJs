using SharpJs.Web;

[Chunk("scheduling.js")]
public static partial class Scheduling
{
    public static async Task<int> Timers(int mode)
    {
        var local = new AsyncLocal<int> { Value = 11 };
        var done = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        int count = 0;
        Timer? timer = null;
        void Tick(object? state)
        {
            int tick = Interlocked.Increment(ref count);
            if (mode == 1 && tick == 1)
            {
                timer!.Change(TimeSpan.FromMilliseconds(5), Timeout.InfiniteTimeSpan);
                local.Value = 88;
                return;
            }
            if (mode == 2 && tick < 2) return;
            timer!.Dispose();
            done.TrySetResult((int)state! + tick + local.Value);
        }

        try
        {
            if (mode == 3) timer = new Timer(Tick, null, -2, 0);
            if (mode == 4) timer = new Timer(Tick, null, 0L, uint.MaxValue);
            if (mode == 5) timer = new Timer(null!, null, -1, -1);
            timer = mode == 1
                ? new Timer(Tick, 10, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan)
                : new Timer(Tick, 10, -1L, -1L);
            local.Value = 29;
            if (mode == 6)
            {
                timer.Dispose();
                return timer.Change(0, 0) ? -1 : 1;
            }
            if (mode == 7) return timer.Change(0xFFFFFFFEL, 0) && timer.Change(-1, -1) ? 1 : -1;
            if (mode == 8) return timer.Change(-1, -2) ? 1 : -1;
            if (!timer.Change(1, mode == 2 ? 10 : 0)) return -2;
            using var timeout = new CancellationTokenSource();
            Task watchdog = Task.Delay(3000, timeout.Token);
            if (await Task.WhenAny(done.Task, watchdog) != done.Task) return -3;
            timeout.Cancel();
            return await done.Task + local.Value;
        }
        catch (ArgumentNullException) { return 3; }
        catch (ArgumentOutOfRangeException) { return 4; }
        catch (ObjectDisposedException) { return 5; }
        finally { timer?.Dispose(); }
    }

    public static long Counters(int mode)
    {
        Thread.SpinWait(mode - 1);
        long value = 1L << 40;
        long result = mode switch
        {
            0 => Interlocked.Increment(ref value),
            1 => Interlocked.Decrement(ref value),
            _ => Interlocked.Add(ref value, -(1L << 41) + 9)
        };
        return result == value ? value : 0;
    }

    public static bool Background(int mode)
    {
        var thread = Thread.CurrentThread;
        bool before = thread.IsBackground;
        try
        {
            thread.IsBackground = mode != 0;
            return Thread.CurrentThread.IsBackground;
        }
        finally { thread.IsBackground = before; }
    }
}
