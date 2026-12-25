using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SharpJs.Web;

[ESModule("async-m12.js")]
public static class AsyncM12
{
    public static async Task<int> WhenAllInts(int a, int b)
    {
        var tasks = new[] { Value(a), Value(b) };
        var results = await Task.WhenAll(tasks);
        return results[0] + results[1];
    }

    public static async Task<int> WhenAllSpan(int a, int b)
    {
        var tasks = new[] { Value(a), Value(b) };
        var results = await Task.WhenAll<int>(tasks.AsSpan());
        return results[0] * 10 + results[1];
    }

    public static async Task<int> WhenAllEnumerable()
    {
        IEnumerable<Task<int>> tasks = new[] { Value(4), Value(7) };
        var results = await Task.WhenAll(tasks);
        return results[0] + results[1];
    }

    public static async Task<int> CancelBeforeDelay()
    {
        using var source = new CancellationTokenSource();
        source.Cancel();
        try
        {
            await Task.Delay(50, source.Token);
            return 0;
        }
        catch (OperationCanceledException)
        {
            return source.Token.IsCancellationRequested ? 1 : -1;
        }
    }

    public static async Task<int> CancelAfterDelay()
    {
        using var source = new CancellationTokenSource();
        source.CancelAfter(1);
        try
        {
            await Task.Delay(5000, source.Token);
            return 0;
        }
        catch (OperationCanceledException)
        {
            return 1;
        }
    }

    public static async Task<int> CallbackAndDispose()
    {
        using var source = new CancellationTokenSource();
        var seen = 0;
        using (source.Token.Register(() => seen += 1000)) { }
        using (source.Token.Register(() => seen += 5))
        {
            source.Cancel();
        }
        using (source.Token.Register(() => seen += 100))
        {
        }
        await Task.Yield();
        return seen + (source.IsCancellationRequested ? 1 : 0);
    }

    public static int CallbackOrder(bool stop)
    {
        using var source = new CancellationTokenSource();
        int seen = 0;
        using var first = source.Token.Register(() => seen = seen * 10 + 1);
        using var middle = source.Token.Register(() => throw new InvalidOperationException());
        using var last = source.Token.Register(() => seen = seen * 10 + 3);
        try { source.Cancel(stop); }
        catch (InvalidOperationException) { return seen + 100; }
        catch (AggregateException) { return seen + 200; }
        return -1;
    }

    public static async Task<int> TokenState(int value)
    {
        using var source = new CancellationTokenSource(-1);
        var token = source.Token;
        int seen = 0;
        using var registration = token.Register(state => seen = (int)state!, value);
        if (!token.CanBeCanceled || CancellationToken.None.CanBeCanceled) return -1;
        token.ThrowIfCancellationRequested();
        await source.CancelAsync();
        try { token.ThrowIfCancellationRequested(); }
        catch (OperationCanceledException) { return seen; }
        return -2;
    }

    public static async Task<int> AsyncResource(bool fail)
    {
        var log = 0;
        try
        {
            await using (var resource = new Resource(() => log = log * 10 + 7))
            {
                log = 1;
                await Task.Yield();
                if (fail) throw new InvalidOperationException();
                log = 2;
            }
        }
        catch (InvalidOperationException)
        {
            return log + 100;
        }
        return log;
    }

    private sealed class Resource(Action dispose) : IAsyncDisposable
    {
        public async ValueTask DisposeAsync()
        {
            await Task.Yield();
            dispose();
        }
    }

    private static async Task<int> Value(int x)
    {
        await Task.Yield();
        return x;
    }
}
