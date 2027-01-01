using System.Threading;

[SharpJs.Web.Chunk("events.js")]
public static class EventProbe
{
    private sealed class Work : IThreadPoolWorkItem
    {
        internal readonly AutoResetEvent Ready = new(false);
        internal readonly ManualResetEvent Start = new(false);
        internal readonly AutoResetEvent Done = new(false);
        internal int Result;
        internal long Total = 1L << 40;

        internal void WithoutContext() => Interlocked.Add(ref Result, Local.Value);
        internal void WithArgument(object? state) => Interlocked.Add(ref Result, Local.Value + (int)state!);

        internal void ExecuteThread()
        {
            var current = Thread.CurrentThread;
            int value = current.Name == "event-probe" && current.IsBackground ? 1 : -100;
            current.Name = "worker";
            Ready.Set();
            if (!Start.WaitOne(5000) || !Start.WaitOne(0)) value = -200;
            Interlocked.Add(ref Total, 17L);
            Interlocked.Add(ref Result, value);
            Done.Set();
        }

        void IThreadPoolWorkItem.Execute()
        {
            Interlocked.Add(ref Result, Thread.CurrentThread.IsThreadPoolThread && Local.Value == 0 ? 10 : -300);
            Interlocked.Increment(ref Total);
            Done.Set();
        }
    }

    private static readonly AsyncLocal<int> Local = new();

    public static int Run()
    {
        var state = new Work();
        var thread = new Thread(state.ExecuteThread) { Name = "event-probe", IsBackground = true };
        thread.Start();
        if (!state.Ready.WaitOne(5000) || state.Ready.WaitOne(0) || thread.Name != "worker") return -1;
        state.Start.Set();
        if (!state.Done.WaitOne(5000) || !thread.Join(5000)) return -2;
        if (state.Done.WaitOne(5)) return -3;
        int previous = Local.Value;
        try
        {
            Local.Value = 8;
            var first = new Thread(state.WithoutContext);
            var second = new Thread(state.WithArgument);
            first.UnsafeStart();
            second.UnsafeStart(0);
            if (!first.Join(5000) || !second.Join(5000)) return -5;
            if (!ThreadPool.UnsafeQueueUserWorkItem(state, true) || !state.Done.WaitOne(5000)) return -4;
            return state.Result + (int)(state.Total - (1L << 40));
        }
        finally
        {
            Local.Value = previous;
            state.Ready.Dispose();
            state.Start.Dispose();
            state.Done.Dispose();
        }
    }
}
