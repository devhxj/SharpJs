using System;
using System.Threading.Tasks;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    public static async Task<int> Run(int x)
    {
        const TaskCreationOptions async = TaskCreationOptions.RunContinuationsAsynchronously;
        var state = new object();
        var a = new TaskCompletionSource(state);
        var b = new TaskCompletionSource<int>(state);
        var c = new TaskCompletionSource(state, async);
        var d = new TaskCompletionSource<int>(state, async);
        var e = new TaskCompletionSource(async);
        if (a.Task.AsyncState != state || b.Task.AsyncState != state || c.Task.AsyncState != state ||
            d.Task.AsyncState != state || e.Task.AsyncState != null) return -1;
        try { _ = new TaskCompletionSource<int>(TaskCreationOptions.LongRunning); return -2; }
        catch (ArgumentOutOfRangeException) { }
        var observed = d.Task.ContinueWith(t => t.AsyncState == state ? t.Result : -3,
            TaskContinuationOptions.ExecuteSynchronously);
        d.SetResult(x);
        if (!d.Task.IsCompleted || await observed != x) return -4;
        return 1000 + x;
    }
}
