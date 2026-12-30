using System.Threading;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        using var left = new CancellationTokenSource();
        using var right = new CancellationTokenSource();
        using var single = CancellationTokenSource.CreateLinkedTokenSource(left.Token);
        using var pair = CancellationTokenSource.CreateLinkedTokenSource(left.Token, right.Token);
        using var local = CancellationTokenSource.CreateLinkedTokenSource(right.Token);
        var disposed = CancellationTokenSource.CreateLinkedTokenSource(left.Token, right.Token);
        var before = disposed.Token;
        disposed.Dispose();
        disposed.Dispose();
        local.Cancel();
        if (right.IsCancellationRequested || pair.IsCancellationRequested) return -1;
        if (single.Token == left.Token || single.IsCancellationRequested) return -2;
        var hits = 0;
        pair.Token.Register(() => hits++);
        if (x < 0) left.Cancel();
        else right.Cancel();
        if (single.IsCancellationRequested != (x < 0) || !pair.IsCancellationRequested) return -3;
        left.Cancel();
        right.Cancel();
        if (hits != 1 || before.IsCancellationRequested || !single.IsCancellationRequested) return -4;
        using var immediate = CancellationTokenSource.CreateLinkedTokenSource(left.Token);
        using var empty = CancellationTokenSource.CreateLinkedTokenSource(CancellationToken.None);
        if (!immediate.IsCancellationRequested || !empty.Token.CanBeCanceled || empty.IsCancellationRequested) return -5;
        return 10 + x;
    }
}
