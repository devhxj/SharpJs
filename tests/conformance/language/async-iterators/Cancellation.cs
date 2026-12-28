using System;
using System.Threading;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        using var source = new CancellationTokenSource(-1);
        var token = source.Token;
        if (!token.CanBeCanceled || CancellationToken.None.CanBeCanceled) return -1;
        var result = 0;
        using (token.Register(() => result++)) { }
        using var listener = token.Register(state => result += (int)state!, x);
        source.CancelAfter(-1);
        source.Cancel(false);
        if (!source.IsCancellationRequested || !token.IsCancellationRequested || result != x) return -2;
        source.Cancel();
        source.Dispose();
        token.Register(() => result += 3);
        if (result != x + 3) return -3;
        using var pending = new CancellationTokenSource();
        var old = pending.Token;
        pending.Dispose();
        var registration = old.Register(() => result += 8);
        if (registration.Unregister() || registration.Token.CanBeCanceled || result != x + 3) return -4;
        try { _ = old.Register((Action)null!); return -5; }
        catch (ArgumentNullException error) { if (error.ParamName != "callback") return -6; }
        return result + 37;
    }
}
