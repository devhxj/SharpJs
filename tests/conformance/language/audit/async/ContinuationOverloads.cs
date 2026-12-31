using System;
using System.Threading;
using System.Threading.Tasks;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    public static async Task<int> Run(int x)
    {
        var typed = Task.FromResult(x);
        Task task = typed;
        object state = new object();
        var scheduler = TaskScheduler.Default;
        var token = CancellationToken.None;
        var options = TaskContinuationOptions.ExecuteSynchronously;
        if (scheduler != TaskScheduler.Current) return -1;

        int hits = 0;
        Action<Task> act = t => { if (t == task) ++hits; };
        Action<Task<int>> read = t => { if (t == typed) ++hits; };
        Action<Task, object> use = (t, s) => { if (t == task && s == state) ++hits; };
        Action<Task<int>, object> visit = (t, s) => { if (t == typed && s == state) ++hits; };
        await task.ContinueWith(act);
        await task.ContinueWith(act, token);
        await task.ContinueWith(act, scheduler);
        await task.ContinueWith(act, options);
        await task.ContinueWith(act, token, options, scheduler);
        await typed.ContinueWith(read);
        await typed.ContinueWith(read, token);
        await typed.ContinueWith(read, scheduler);
        await typed.ContinueWith(read, options);
        await typed.ContinueWith(read, token, options, scheduler);

        var first = task.ContinueWith(use, state);
        if (first.AsyncState != state) return -2;
        await first;
        await task.ContinueWith(use, state, token);
        await task.ContinueWith(use, state, scheduler);
        await task.ContinueWith(use, state, options);
        await task.ContinueWith(use, state, token, options, scheduler);
        await typed.ContinueWith(visit, state);
        await typed.ContinueWith(visit, state, token);
        await typed.ContinueWith(visit, state, scheduler);
        await typed.ContinueWith(visit, state, options);
        await typed.ContinueWith(visit, state, token, options, scheduler);
        if (hits != 20) return -3;

        if (await task.ContinueWith(t => t == task ? 'a' : 'b') != 'a' ||
            !await task.ContinueWith(t => t.IsCompleted, token) ||
            !await task.ContinueWith(t => t == typed, scheduler) ||
            await task.ContinueWith(t => t.Status, options) != TaskStatus.RanToCompletion ||
            await task.ContinueWith(t => x, token, options, scheduler) != x) return -4;
        if (await typed.ContinueWith(t => t.Result) != x ||
            await typed.ContinueWith(t => t.Result, token) != x ||
            await typed.ContinueWith(t => t.Result, scheduler) != x ||
            await typed.ContinueWith(t => t.Result, options) != x ||
            await typed.ContinueWith(t => t.Result, token, options, scheduler) != x) return -5;

        Func<Task, object, bool> valid = (t, s) => t == task && s == state;
        if (!await task.ContinueWith(valid, state) ||
            !await task.ContinueWith(valid, state, token) ||
            !await task.ContinueWith(valid, state, scheduler) ||
            !await task.ContinueWith(valid, state, options) ||
            !await task.ContinueWith(valid, state, token, options, scheduler)) return -6;
        if (await typed.ContinueWith((t, s) => s == state ? t.Result : x + 1, state) != x ||
            await typed.ContinueWith((t, s) => t.Result, state, token) != x ||
            await typed.ContinueWith((t, s) => t.Result, state, scheduler) != x ||
            await typed.ContinueWith((t, s) => t.Result, state, options) != x ||
            await typed.ContinueWith((t, s) => t.Result, state, token, options, scheduler) != x) return -7;
        try { await task.ContinueWith(act, options | TaskContinuationOptions.LongRunning); return -8; }
        catch (ArgumentOutOfRangeException) { }
        try { await typed.ContinueWith(read, (TaskScheduler)null); return -9; }
        catch (ArgumentNullException) { }
        try { await task.ContinueWith((Action<Task>)null); return -10; }
        catch (ArgumentNullException) { }
        var pending = new TaskCompletionSource<int>();
        var source = new CancellationTokenSource();
        var early = pending.Task.ContinueWith(read, source.Token);
        var late = pending.Task.ContinueWith(read, source.Token, TaskContinuationOptions.LazyCancellation, scheduler);
        source.Cancel();
        if (!early.IsCanceled || late.IsCompleted) return -11;
        try { await early; return -14; }
        catch (TaskCanceledException ex) { if (ex.CancellationToken != source.Token) return -15; }
        var canceled = pending.Task.ContinueWith(read, source.Token);
        if (!canceled.IsCanceled) return -16;
        try { await canceled; return -17; }
        catch (TaskCanceledException ex) { if (ex.CancellationToken != source.Token) return -18; }
        pending.SetResult(1);
        try { await late; return -12; }
        catch (TaskCanceledException ex) { if (!late.IsCanceled || ex.CancellationToken != source.Token) return -13; }
        return 1100 + hits + x;
    }
}
