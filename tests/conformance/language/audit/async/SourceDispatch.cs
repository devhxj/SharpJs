using System;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Sources;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    // 同步投递允许在 Complete 返回前核对回调次数，消除对计时器的依赖。
    private sealed class Dispatcher : SynchronizationContext
    {
        public int Posts;

        public override void Post(SendOrPostCallback callback, object state)
        {
            Posts++;
            var saved = Current;
            SetSynchronizationContext(this);
            try { callback(state); }
            finally { SetSynchronizationContext(saved); }
        }
    }

    private sealed class Source : IValueTaskSource<int>
    {
        private Action<object> callback;
        private object state;
        private SynchronizationContext target;
        private bool completed;

        public ValueTaskSourceStatus GetStatus(short token) =>
            completed ? ValueTaskSourceStatus.Succeeded : ValueTaskSourceStatus.Pending;

        public void OnCompleted(Action<object> continuation, object context, short token,
            ValueTaskSourceOnCompletedFlags flags)
        {
            if (callback != null || token != 7 ||
                (flags & ValueTaskSourceOnCompletedFlags.FlowExecutionContext) != 0)
                throw new InvalidOperationException();
            callback = continuation;
            state = context;
            if ((flags & ValueTaskSourceOnCompletedFlags.UseSchedulingContext) != 0)
                target = SynchronizationContext.Current;
        }

        public int GetResult(short token) => token == 7 && completed ? 9 : throw new InvalidOperationException();

        public void Complete()
        {
            completed = true;
            if (target == null) callback(state);
            else target.Post(s => callback(s), state);
        }
    }

    private static async Task<int> Read(Source source, bool capture, Dispatcher expected, AsyncLocal<int> local)
    {
        int n = await new ValueTask<int>(source, 7).ConfigureAwait(capture);
        int before = local.Value;
        local.Value = -1;
        return SynchronizationContext.Current == expected && before == 51 ? n : -2;
    }

    public static async Task<int> Run(int x)
    {
        var previous = SynchronizationContext.Current;
        var registered = new Dispatcher();
        var completing = new Dispatcher();
        var local = new AsyncLocal<int>();
        var first = new Source();
        var second = new Source();
        Task<int> captured, direct;
        try
        {
            SynchronizationContext.SetSynchronizationContext(registered);
            local.Value = 51;
            captured = Read(first, true, registered, local);
            direct = Read(second, false, completing, local);
            local.Value = 82;
            SynchronizationContext.SetSynchronizationContext(completing);
            first.Complete();
            second.Complete();
            if (registered.Posts != 1 || completing.Posts != 0) return -3;
            if (SynchronizationContext.Current != completing || local.Value != 82) return -4;
        }
        finally { SynchronizationContext.SetSynchronizationContext(previous); }
        if (await captured != 9 || await direct != 9) return -5;
        return 1000 + x;
    }
}
