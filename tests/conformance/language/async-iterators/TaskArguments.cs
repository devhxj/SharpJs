using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private static IEnumerable<Task> TwoTasks()
    {
        yield return Task.CompletedTask;
        yield return null;
    }

    private static bool InvalidToken(int kind)
    {
        try
        {
            switch (kind)
            {
                case 0: _ = Task.FromCanceled(default); break;
                case 1: _ = Task.FromCanceled<int>(default); break;
                case 2: _ = ValueTask.FromCanceled(default); break;
                default: _ = ValueTask.FromCanceled<int>(default); break;
            }
        }
        catch (ArgumentOutOfRangeException e) { return e.ParamName == "cancellationToken"; }
        return false;
    }

    private static bool NullArgument(int kind, string name)
    {
        try
        {
            switch (kind)
            {
                case 0: _ = Task.FromException(null); break;
                case 1: _ = Task.FromException<int>(null); break;
                case 2: _ = ValueTask.FromException(null); break;
                case 3: _ = ValueTask.FromException<int>(null); break;
                case 4: _ = new ValueTask(null); break;
                case 5: _ = new ValueTask<int>(null); break;
                case 6: _ = Task.WhenAny(null, Task.CompletedTask); break;
                case 7: _ = Task.WhenAny(Task.CompletedTask, null); break;
                default: _ = Task.WhenAny((Task[])null); break;
            }
        }
        catch (ArgumentNullException e) { return e.ParamName == name; }
        return false;
    }

    public static int Run(int x)
    {
        for (int i = 0; i < 4; i++)
            if (!InvalidToken(i) || !NullArgument(i, "exception")) return -10 - i;
        if (!NullArgument(4, "task") || !NullArgument(5, "task")) return -14;
        if (!NullArgument(6, "task1") || !NullArgument(7, "task2") || !NullArgument(8, "tasks")) return -15;
        try { _ = Task.WhenAny(new Task[0]); return -16; }
        catch (ArgumentException e) { if (e.ParamName != "tasks") return -17; }
        try { _ = Task.WhenAny(new Task[] { Task.CompletedTask, null }); return -18; }
        catch (ArgumentNullException e) { if (e.ParamName != "task2") return -19; }
        try { _ = Task.WhenAny(new Task<int>[] { null, Task.FromResult(x) }); return -29; }
        catch (ArgumentNullException e) { if (e.ParamName != "task1") return -30; }
        try { _ = Task.WhenAny(TwoTasks()); return -31; }
        catch (ArgumentException e) { if (e.ParamName != "tasks") return -32; }
        try { _ = Task.WhenAny(new Task[] { Task.CompletedTask, null, Task.CompletedTask }); return -33; }
        catch (ArgumentException e) { if (e.ParamName != "tasks") return -34; }

        var source = new CancellationTokenSource();
        source.Cancel();
        try { _ = Task.Delay(-2, source.Token); return -20; }
        catch (ArgumentOutOfRangeException e) { if (e.ParamName != "millisecondsDelay") return -21; }
        if (!Task.Delay(0, source.Token).IsCanceled) return -22;
        source.Dispose();
        try { source.CancelAfter(-2); return -23; }
        catch (ArgumentOutOfRangeException e) { if (e.ParamName != "millisecondsDelay") return -24; }
        try { _ = Task.Delay(-2); return -25; }
        catch (ArgumentOutOfRangeException e) { if (e.ParamName != "millisecondsDelay") return -26; }
        try { _ = new CancellationTokenSource(-2); return -27; }
        catch (ArgumentOutOfRangeException e) { if (e.ParamName != "millisecondsDelay") return -28; }
        return x + 31;
    }
}
