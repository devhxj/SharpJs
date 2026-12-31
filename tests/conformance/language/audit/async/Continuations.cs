using System;
using System.Threading;
using System.Threading.Tasks;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    public static async Task<int> Run(int x)
    {
        var source = new TaskCompletionSource<int>();
        var task = source.Task;
        int seen = -1;
        var next = task.ContinueWith(t => t.Result + 10);
        var identity = task.ContinueWith(t => ReferenceEquals(t, task) ? t.Result : -2);
        var watch = task.ContinueWith(t => { seen = t.Result; }, TaskContinuationOptions.ExecuteSynchronously);
        if (next.IsCompleted || watch.IsCompleted) return -1;
        source.SetResult(x);
        if (seen != x || !watch.IsCompletedSuccessfully) return -2;
        if (await next != x + 10 || await identity != x) return -3;
        var failure = new InvalidOperationException("fault");
        var failed = Task.FromException<int>(failure);
        var observed = failed.ContinueWith(t => t.Result);
        try { return await observed; }
        catch (AggregateException ex)
        {
            if (ex.InnerException != failure || !observed.IsFaulted) return -4;
        }
        var token = new CancellationToken(true);
        var canceled = Task.FromCanceled<int>(token);
        var read = canceled.ContinueWith(t => t.Result);
        try { return await read; }
        catch (AggregateException ex)
        {
            if (ex.InnerException is not TaskCanceledException || !read.IsFaulted) return -5;
        }
        var skipped = task.ContinueWith(t => t.Result + 1, TaskContinuationOptions.OnlyOnFaulted);
        try { return await skipped; }
        catch (TaskCanceledException) { if (!skipped.IsCanceled) return -6; }
        var filtered = failed.ContinueWith(t => t.Exception.InnerException == failure, TaskContinuationOptions.OnlyOnFaulted);
        if (!await filtered) return -7;
        var recovery = canceled.ContinueWith(t => t.IsCanceled ? 1 : 0, TaskContinuationOptions.OnlyOnCanceled);
        if (await recovery != 1) return -8;
        var inner = new TaskCompletionSource<int>();
        var nested = task.ContinueWith(t => inner.Task);
        var winner = await nested;
        if (winner != inner.Task || winner.IsCompleted) return -9;
        inner.SetResult(x);
        await task.ContinueWith(t => { seen = t.Result + 1; });
        var afterYield = task.ContinueWith(async t => { await Task.Yield(); return t.Result; });
        if (await await afterYield != x) return -10;
        return seen + await winner + 1000;
    }
}
