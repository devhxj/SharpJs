using System;
using System.Threading;
using System.Threading.Tasks;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    public static async Task<int> Run(int x)
    {
        var value = new TaskCompletionSource<int>();
        var ready = new TaskCompletionSource();
        var first = value.Task;
        var second = ready.Task;
        if (first.IsCompleted || second.IsCompleted || ReferenceEquals(value, first)) return -1;
        if ((object)value is not TaskCompletionSource<int> || (object)ready is not TaskCompletionSource) return -2;
        value.SetResult(x);
        ready.SetResult();
        if (!ReferenceEquals(first, value.Task) || !ReferenceEquals(second, ready.Task)) return -3;
        if (value.TrySetResult(99) || ready.TrySetResult()) return -4;
        try { value.SetResult(99); return -5; } catch (InvalidOperationException) { }
        try { ready.SetResult(); return -6; } catch (InvalidOperationException) { }
        await second;
        if (await first != x || await first != x) return -7;

        var error = new OperationCanceledException();
        var fault = new TaskCompletionSource<int>();
        var failed = new TaskCompletionSource();
        fault.SetException(error);
        failed.SetException(error);
        if (fault.TrySetException(error) || failed.TrySetException(error)) return -8;
        try { failed.TrySetException((Exception)null!); return -9; } catch (ArgumentNullException) { }
        if (!fault.Task.IsFaulted || !failed.Task.IsFaulted) return -10;
        try { await fault.Task; return -11; } catch (Exception e) { if (!ReferenceEquals(e, error)) return -12; }
        try { await failed.Task; return -13; } catch (Exception e) { if (!ReferenceEquals(e, error)) return -14; }

        using var cts = new CancellationTokenSource();
        var canceled = new TaskCompletionSource<int>();
        var stopped = new TaskCompletionSource();
        canceled.SetCanceled(cts.Token);
        stopped.SetCanceled(cts.Token);
        if (canceled.TrySetCanceled() || stopped.TrySetCanceled() || cts.IsCancellationRequested) return -15;
        try { await canceled.Task; return -16; } catch (TaskCanceledException e) { if (e.CancellationToken != cts.Token) return -17; }
        try { await stopped.Task; return -18; } catch (TaskCanceledException e) { if (e.CancellationToken != cts.Token) return -19; }
        var a = new TaskCompletionSource<int>();
        var b = new TaskCompletionSource();
        a.SetCanceled();
        b.SetCanceled();
        if (!a.Task.IsCanceled || !b.Task.IsCanceled) return -20;
        if (a.TrySetCanceled(cts.Token) || b.TrySetCanceled(cts.Token)) return -21;
        var complete = new TaskCompletionSource<int>();
        if (!complete.TrySetResult(x)) return -22;
        return 100 + await complete.Task;
    }
}
