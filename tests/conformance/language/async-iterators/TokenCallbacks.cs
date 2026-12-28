using System;
using System.Threading;
using System.Threading.Tasks;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    public static async Task<int> Run(int x)
    {
        var hits = 0;
        using var source = new CancellationTokenSource();
        var token = source.Token;
        var first = token.Register(() => hits = hits * 10 + 1);
        var second = token.Register(() => { hits = hits * 10 + 2; first.Dispose(); });
        var third = token.Register(() =>
        {
            hits = hits * 10 + 3;
            token.Register(() => hits = hits * 10 + 4);
        });
        var extra = token.Register(() => hits = -100);
        var copy = extra;
        if (!extra.Unregister() || copy.Unregister() || copy.Token != token || first.Token != token) return -1;
        source.Cancel();
        if (hits != 342 || first.Unregister() || third.Unregister() || second.Token != token) return -2;
        var after = token.Register(() => hits++);
        if (hits != 343 || after.Token.CanBeCanceled || after.Unregister()) return -3;
        using var other = new CancellationTokenSource();
        var error = new InvalidOperationException();
        other.Token.Register(() => hits++);
        other.Token.Register(() => throw error);
        var task = other.CancelAsync();
        if (!other.IsCancellationRequested) return -4;
        try { await task; return -5; }
        catch (AggregateException e) { if (!ReferenceEquals(e.InnerException, error)) return -6; }
        if (hits != 344 || !task.IsFaulted) return -7;
        await other.CancelAsync();
        using var delay = new CancellationTokenSource();
        await Task.Delay(1, delay.Token);
        var pending = Task.Delay(60000, delay.Token);
        delay.CancelAfter(0);
        try { await pending; return -8; }
        catch (TaskCanceledException e) { if (e.CancellationToken != delay.Token) return -9; }
        if (!pending.IsCanceled) return -10;
        return x + hits;
    }
}
