using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    public static async Task<int> Run(int x)
    {
        var first = new TaskCompletionSource<int>();
        var second = new TaskCompletionSource<int>();
        var cancelled = new TaskCompletionSource<int>();
        var one = new FormatException("one");
        var two = new InvalidOperationException("two");
        var three = new Exception("three");
        Task<int>[] inputs = [first.Task, second.Task, cancelled.Task, first.Task];
        var generic = Task.WhenAll(inputs);
        var plain = Task.WhenAll((Task[])inputs);
        inputs[0] = Task.FromResult(8);
        second.SetException(new Exception[] { two, three });
        cancelled.SetCanceled();
        if (generic.IsCompleted || plain.IsCompleted || generic.Exception != null) return -1;
        first.SetException(one);
        if (!generic.IsFaulted || plain.Status != TaskStatus.Faulted) return -2;
        try { await generic; return -3; }
        catch (FormatException ex) { if (!ReferenceEquals(one, ex)) return -4; }
        try { await plain; return -5; }
        catch (InvalidOperationException ex) { if (!ReferenceEquals(two, ex)) return -6; }
        var g = generic.Exception;
        var p = plain.Exception;
        var errors = g.InnerExceptions;
        if (!ReferenceEquals(g.InnerException, one) || errors.Count != 4
            || errors[0] != one || errors[1] != two || errors[2] != three || errors[3] != one) return -7;
        if (p.InnerExceptions[0] != two || p.InnerExceptions[1] != three
            || p.InnerExceptions[2] != one || p.InnerExceptions[3] != one) return -8;
        if (g.Message != "One or more errors occurred. (one) (two) (three) (one)" ||
            ReferenceEquals(g, generic.Exception) || !ReferenceEquals(errors, g.InnerExceptions)) return -9;
        var nested = Task.WhenAll((IEnumerable<Task>)new Task[] { generic, plain });
        if (nested.Exception.InnerExceptions.Count != 8 || nested.Exception.InnerExceptions[4] != two) return -10;
        var token = new CancellationToken(true);
        var failedCancellation = new OperationCanceledException();
        var mixed = Task.WhenAll(Task.FromCanceled(token), Task.FromException(failedCancellation));
        if (!mixed.IsFaulted || mixed.Exception.InnerException != failedCancellation) return -11;
        var canceledOnly = Task.WhenAll(Task.CompletedTask, Task.FromCanceled(token));
        if (!canceledOnly.IsCanceled || canceledOnly.Exception != null || canceledOnly.Status != TaskStatus.Canceled) return -12;
        try { await canceledOnly; return -13; }
        catch (OperationCanceledException e) { if (e.CancellationToken != token) return -14; }
        var last = new TaskCompletionSource<int>();
        var values = Task.WhenAll(last.Task, Task.FromResult(x + 1), last.Task);
        last.SetResult(x);
        if (!values.IsCompletedSuccessfully || values.Status != TaskStatus.RanToCompletion) return -15;
        var result = await values;
        if (result[0] != x || result[1] != x + 1 || result[2] != x) return -16;
        if (last.TrySetException(new List<Exception> { one })) return -17;
        try { first.TrySetException(new Exception[0]); return -18; }
        catch (ArgumentException error) { if (error.ParamName != "exceptions") return -19; }
        return x + 800;
    }
}
