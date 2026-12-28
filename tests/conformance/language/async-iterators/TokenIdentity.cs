using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    public static async Task<int> Run(int x)
    {
        CancellationToken empty = default;
        var canceled = new CancellationToken(true);
        if (empty.CanBeCanceled || empty != CancellationToken.None || new CancellationToken(false) != empty) return -1;
        if (!canceled.IsCancellationRequested || canceled != new CancellationToken(true) || canceled == empty) return -2;
        using var immediate = new CancellationTokenSource(0);
        var token = immediate.Token;
        if (!token.IsCancellationRequested || token == canceled || !token.Equals(immediate.Token)) return -3;
        object boxed = token;
        if (!token.Equals(boxed) || token.Equals((object)1) || !boxed.Equals(immediate.Token)) return -4;
        if (token.GetHashCode() != boxed.GetHashCode() ||
            !EqualityComparer<CancellationToken>.Default.Equals(token, immediate.Token)) return -5;
        try { token.ThrowIfCancellationRequested(); return -6; }
        catch (OperationCanceledException e) { if (e.CancellationToken != token) return -7; }
        try { await Task.FromCanceled<int>(token); return -8; }
        catch (TaskCanceledException e) { if (e.CancellationToken != token) return -9; }
        try { await Task.Delay(0, token); return -10; }
        catch (OperationCanceledException e) { if (e.CancellationToken != token) return -11; }
        var source = new CancellationTokenSource();
        var old = source.Token;
        source.Dispose();
        if (!old.CanBeCanceled || old.IsCancellationRequested || Task.Delay(-1, old).IsCompleted) return -12;
        await Task.Delay(1, old);
        try { _ = source.Token; return -13; }
        catch (ObjectDisposedException) { }
        var operation = source.CancelAsync();
        if (!operation.IsFaulted) return -14;
        try { await operation; return -15; }
        catch (ObjectDisposedException) { }
        return x + 36;
    }
}
