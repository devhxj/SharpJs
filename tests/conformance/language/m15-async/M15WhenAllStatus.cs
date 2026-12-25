using System;
using System.Threading;
using System.Threading.Tasks;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private static async Task Fail()
    {
        await Task.Yield();
        throw new InvalidOperationException();
    }

    public static async Task<int> Run(int x)
    {
        using var source = new CancellationTokenSource();
        source.Cancel();
        var canceled = Task.Delay(-1, source.Token);
        var tasks = new[] { canceled, x < 0 ? Task.CompletedTask : Fail() };
        var all = Task.WhenAll(tasks);
        tasks[0] = Task.CompletedTask;
        tasks[1] = Task.CompletedTask;
        try { await all; }
        catch (InvalidOperationException) { return all.IsFaulted && all.IsCompleted ? 1 : -1; }
        catch (OperationCanceledException) { return all.IsCanceled && canceled.IsCanceled ? 2 : -2; }
        return 0;
    }
}
