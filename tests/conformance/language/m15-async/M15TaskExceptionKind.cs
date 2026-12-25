using System;
using System.Threading;
using System.Threading.Tasks;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static async Task<int> Run(int x)
    {
        using var source = new CancellationTokenSource();
        source.Cancel();
        try { await Task.Delay(1, source.Token); }
        catch (OperationCanceledException cancellation)
        {
            var fault = Task.FromException(cancellation);
            var group = Task.WhenAll(new[] { fault });
            return group.IsCompleted && group.IsFaulted && !group.IsCanceled ? x + 4 : -7;
        }
        return -1;
    }
}
