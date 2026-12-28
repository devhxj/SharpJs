using System;
using System.Threading;
using System.Threading.Tasks;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private record struct Cell(int Count);

    private static int State(ValueTask task) =>
        (task.IsCompleted ? 1 : 0) | (task.IsCompletedSuccessfully ? 2 : 0) |
        (task.IsCanceled ? 4 : 0) | (task.IsFaulted ? 8 : 0);

    private static int State<T>(ValueTask<T> task) =>
        (task.IsCompleted ? 1 : 0) | (task.IsCompletedSuccessfully ? 2 : 0) |
        (task.IsCanceled ? 4 : 0) | (task.IsFaulted ? 8 : 0);

    private static async Task<int> Wait(CancellationToken token)
    {
        await Task.Delay(-1, token);
        return 1;
    }

    public static async Task<int> Run(int x)
    {
        var numbers = new ValueTask<int>[2];
        if (State(default(ValueTask)) != 3 || State(numbers[0]) != 3 || numbers[0].Result != 0) return -10;
        if (!default(ValueTask).Preserve().AsTask().IsCompletedSuccessfully ||
            await numbers[0].AsTask() != 0) return -23;
        numbers[1] = ValueTask.FromResult(x);
        if (State(numbers[1]) != 3 || numbers[1].Result != x) return -11;
        if (await numbers[1].Preserve().AsTask() != x) return -24;
        var original = new Cell(x);
        var completed = new ValueTask<Cell>(original);
        original.Count++;
        var copy = completed.Result;
        copy.Count++;
        if (completed.Result.Count != x || copy.Count != x + 1) return -12;

        using var source = new CancellationTokenSource();
        var token = source.Token;
        var delay = Task.Delay(-1, token);
        var wait = Wait(token);
        var pending = new ValueTask(delay);
        var pendingResult = new ValueTask<int>(wait);
        if (!ReferenceEquals(pending.AsTask(), delay) ||
            !ReferenceEquals(pending.Preserve().AsTask(), delay)) return -25;
        if (!ReferenceEquals(pendingResult.AsTask(), wait) ||
            !ReferenceEquals(pendingResult.Preserve().AsTask(), wait)) return -26;
        if (State(pending) != 0 || State(pendingResult) != 0) return -13;
        source.Cancel();
        try { await pendingResult; return -15; }
        catch (OperationCanceledException) { }
        if (State(pending) != 5 || State(pendingResult) != 5) return -16;
        if (!ReferenceEquals(pending.AsTask(), delay) || !ReferenceEquals(pendingResult.AsTask(), wait)) return -14;
        if (!Task.FromCanceled(token).IsCanceled || !Task.FromCanceled<int>(token).IsCanceled) return -17;
        var canceled = ValueTask.FromCanceled<int>(token);
        if (State(ValueTask.FromCanceled(token)) != 5 || State(canceled) != 5) return -18;
        if (!canceled.Preserve().AsTask().IsCanceled) return -27;
        try { _ = canceled.Result; return -19; }
        catch (TaskCanceledException) { }

        var error = new InvalidOperationException();
        var fault = ValueTask.FromException<int>(error);
        if (State(ValueTask.FromException(error)) != 9 || State(fault) != 9) return -20;
        if (!fault.Preserve().AsTask().IsFaulted) return -28;
        try { await fault.AsTask(); return -29; }
        catch (InvalidOperationException ex) { if (!ReferenceEquals(error, ex)) return -30; }
        try { _ = fault.Result; return -21; }
        catch (InvalidOperationException ex) { if (!ReferenceEquals(error, ex)) return -22; }
        return x + 27;
    }
}
