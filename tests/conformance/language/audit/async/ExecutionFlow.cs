using System;
using System.Threading;
using System.Threading.Tasks;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    private static readonly AsyncLocal<int> Local = new();
    private static readonly AsyncLocal<string> Text = new();

    private struct Cell
    {
        public int Number;
        public object Reference;
    }

    private static async Task<int> Read(int value, Task gate)
    {
        Local.Value = value;
        Text.Value = "inner";
        await gate.ConfigureAwait(false);
        if (Local.Value != value || Text.Value != "inner") return -10000;
        await Task.Yield();
        if (Text.Value != "inner") return -20000;
        return Local.Value;
    }

    private static async Task Throw()
    {
        Local.Value = 39;
        await Task.Yield();
        Local.Value = 14;
        throw new FormatException();
    }

    public static async Task<int> Run(int x)
    {
        if (Local.Value != 0 || Text.Value != null) return -1;
        Local.Value = x + 5;
        Text.Value = "outer";
        var captured = ExecutionContext.Capture();
        var first = new TaskCompletionSource<int>();
        var second = new TaskCompletionSource<int>();
        var a = Read(x + 1, first.Task);
        var b = Read(x + 2, second.Task);
        if (Local.Value != x + 5 || Text.Value != "outer") return -2;
        Local.Value = 77;
        var continuation = first.Task.ContinueWith(t =>
        {
            int saved = Local.Value;
            Local.Value = 900;
            return saved + t.Result;
        }, TaskContinuationOptions.ExecuteSynchronously);
        Local.Value = 65;
        second.SetResult(2);
        if (await b != x + 2 || Local.Value != 65) return -3;
        first.SetResult(5);
        if (Local.Value != 65 || await continuation != 82 || await a != x + 1) return -4;
        try { await Throw(); return -5; }
        catch (FormatException) { if (Local.Value != 65) return -6; }
        try
        {
            ExecutionContext.Run(captured, state =>
            {
                if (Local.Value != x + 5 || !ReferenceEquals(state, first)) throw new InvalidOperationException();
                Local.Value = 23;
                throw new ArgumentException();
            }, first);
            return -7;
        }
        catch (ArgumentException) { if (Local.Value != 65) return -8; }
        var copy = captured.CreateCopy();
        ExecutionContext.Run(copy, _ =>
        {
            if (Local.Value != x + 5) throw new InvalidOperationException();
        }, null);
        copy.Dispose();
        var asyncRead = first.Task.ContinueWith(t => Local.Value);
        Local.Value = 37;
        if (await asyncRead != 65 || Local.Value != 37) return -9;

        var holder = new AsyncLocal<Cell>();
        if (holder.Value.Number != 0 || holder.Value.Reference != null) return -10;
        var cell = new Cell { Number = 5, Reference = first };
        holder.Value = cell;
        cell.Number++;
        var copyOfValue = holder.Value;
        copyOfValue.Number++;
        await Task.Yield();
        if (holder.Value.Number != 5 || !ReferenceEquals(holder.Value.Reference, first)) return -11;
        var reference = new AsyncLocal<object>();
        reference.Value = second;
        var saved = ExecutionContext.Capture();
        reference.Value = null;
        ExecutionContext.Run(saved, _ =>
        {
            if (!ReferenceEquals(reference.Value, second)) throw new InvalidOperationException();
            reference.Value = first;
        }, null);
        if (reference.Value != null) return -12;
        return 1000 + x;
    }
}
