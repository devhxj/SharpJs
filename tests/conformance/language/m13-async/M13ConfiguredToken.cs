using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private sealed class Source : IAsyncEnumerable<int>, IAsyncEnumerator<int>
    {
        public int Current { get; private set; }
        public int Count;
        public IAsyncEnumerator<int> GetAsyncEnumerator(CancellationToken token)
        {
            Current = token.IsCancellationRequested ? 31 : 19;
            return this;
        }
        public ValueTask<bool> MoveNextAsync() => new ValueTask<bool>(Count++ == 0);
        public ValueTask DisposeAsync()
        {
            Count += 10;
            return ValueTask.CompletedTask;
        }
    }

    public static async Task<int> Run(int x)
    {
        var cts = new CancellationTokenSource();
        if (x < 0) cts.Cancel();
        var source = new Source();
        int result = 0;
        await foreach (int item in source.WithCancellation(cts.Token)) result += item;
        return result + source.Count;
    }
}
