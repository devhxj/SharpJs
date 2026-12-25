using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SharpJs.Web;

[ESModule("async-interfaces.js")]
public static class AsyncInterfaces
{
    private static int trace;

    private sealed class Source(int limit) : IAsyncEnumerable<int>
    {
        IAsyncEnumerator<int> IAsyncEnumerable<int>.GetAsyncEnumerator(CancellationToken cancellationToken)
        {
            trace = 1;
            return new Cursor(limit);
        }
    }

    private sealed class Cursor(int limit) : IAsyncEnumerator<int>
    {
        private int current;
        int IAsyncEnumerator<int>.Current => current;

        async ValueTask<bool> IAsyncEnumerator<int>.MoveNextAsync()
        {
            await Task.Yield();
            return ++current <= limit;
        }

        async ValueTask IAsyncDisposable.DisposeAsync()
        {
            await Task.Yield();
            trace = trace * 10 + 9;
        }

        public ValueTask DisposeAsync()
        {
            trace = trace * 10 + 8;
            return ValueTask.CompletedTask;
        }
    }

    public static async Task<int> Enumerate(int limit, int stop)
    {
        IAsyncEnumerable<int> source = new Source(limit);
        await foreach (var number in source)
        {
            trace = trace * 10 + number;
            if (number == stop) break;
        }
        return trace;
    }

    public static async Task<int> Use(bool fail)
    {
        trace = 1;
        var item = new Cursor(0);
        await item.DisposeAsync();
        try
        {
            await using (IAsyncDisposable resource = item)
            {
                trace = trace * 10 + 2;
                if (fail) throw new InvalidOperationException();
                await Task.Yield();
                trace = trace * 10 + 3;
            }
        }
        catch (InvalidOperationException)
        {
            trace = trace * 10 + 4;
        }
        return trace;
    }
}
