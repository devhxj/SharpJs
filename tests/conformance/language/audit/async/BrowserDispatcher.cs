using System;
using System.Threading;
using System.Threading.Tasks;
using SharpJs;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    private static async Task<int> Observe(SynchronizationContext target, Task gate, AsyncLocal<int> local)
    {
        await gate;
        if (SynchronizationContext.Current != target || local.Value != 15) return -1;
        await Task.Yield();
        if (SynchronizationContext.Current != target || local.Value != 15) return -2;
        return 1;
    }

    private static async Task<int> ObserveDefault(Task gate, AsyncLocal<int> local)
    {
        await new ValueTask(gate).ConfigureAwait(false);
        if (SynchronizationContext.Current != null || local.Value != 15) return -3;
        return 1;
    }

    public static async Task<int> Run(int x)
    {
        var dispatcher = new BrowserSynchronizationContext();
        var copy = dispatcher.CreateCopy();
        if (copy == dispatcher || copy is not BrowserSynchronizationContext) return -4;
        var local = new AsyncLocal<int>();
        local.Value = 15;
        var done = new TaskCompletionSource<int>();
        var gate = new TaskCompletionSource<int>();
        var previous = SynchronizationContext.Current;
        Task<int> task, other;
        SynchronizationContext.SetSynchronizationContext(dispatcher);
        try
        {
            task = Observe(dispatcher, gate.Task, local);
            other = ObserveDefault(gate.Task, local);
            copy.Post(o => done.SetResult(SynchronizationContext.Current == copy && local.Value == 15 ? (int)o! : -10), 23);
        }
        finally { SynchronizationContext.SetSynchronizationContext(previous); }
        local.Value = 41;
        gate.SetResult(1);
        int result = await task;
        if (result != 1) return result;
        if (await other != 1) return -3;
        if (await done.Task != 23 || SynchronizationContext.Current != previous || local.Value != 41) return -5;
        return 1000 + x;
    }
}
