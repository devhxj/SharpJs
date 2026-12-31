using System;
using System.Threading;
using System.Threading.Tasks;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    private sealed class Dispatcher : SynchronizationContext
    {
        public int Posts;
        public override void Post(SendOrPostCallback callback, object state)
        {
            Posts++;
            base.Post(_ =>
            {
                var previous = Current;
                SetSynchronizationContext(this);
                try { callback(state); }
                finally { SetSynchronizationContext(previous); }
            }, null);
        }
    }

    private static async Task<int> Read(Dispatcher dispatcher, Task gate, AsyncLocal<int> local, bool capture)
    {
        if (SynchronizationContext.Current != dispatcher) return -1;
        await Task.CompletedTask.ConfigureAwait(false);
        if (SynchronizationContext.Current != dispatcher) return -2;
        await gate.ConfigureAwait(capture);
        if (!capture) return SynchronizationContext.Current == null && local.Value == 23 ? 0 : -4;
        if (SynchronizationContext.Current != dispatcher || local.Value != 23) return -3;
        await Task.Yield();
        if (SynchronizationContext.Current != dispatcher || local.Value != 23) return -9;
        return dispatcher.Posts;
    }

    public static async Task<int> Run(int x)
    {
        var previous = SynchronizationContext.Current;
        var dispatcher = new Dispatcher();
        var local = new AsyncLocal<int>();
        local.Value = 23;
        var gate = new TaskCompletionSource<int>();
        Task<int> task, other;
        SynchronizationContext.SetSynchronizationContext(dispatcher);
        try
        {
            // Both awaiters have subscribed before the gate opens. Configuring the second cannot change the first.
            task = Read(dispatcher, gate.Task, local, true);
            other = Read(dispatcher, gate.Task, local, false);
            if (SynchronizationContext.Current != dispatcher) return -5;
        }
        finally { SynchronizationContext.SetSynchronizationContext(previous); }
        local.Value = 91;
        gate.SetResult(1);
        if (await task != 2 || await other != 0 || local.Value != 91 || SynchronizationContext.Current != previous) return -6;
        var sent = 0;
        var copy = dispatcher.CreateCopy();
        if (copy == dispatcher) return -7;
        copy.Send(o => sent = (int)o, x + 5);
        if (sent != x + 5) return -8;
        return 1000 + x;
    }
}
