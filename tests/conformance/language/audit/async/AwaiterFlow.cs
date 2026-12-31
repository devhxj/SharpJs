using System;
using System.Threading;
using System.Threading.Tasks;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    private static readonly AsyncLocal<int> Local = new();

    private static async Task<int> Read(int mode)
    {
        var gate = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        var done = new TaskCompletionSource<int>();
        var task = gate.Task;
        Local.Value = 24;
        Action callback = () =>
        {
            var current = Local.Value;
            Local.Value = 81;
            done.SetResult(current);
        };
        switch (mode)
        {
            case 0: task.GetAwaiter().OnCompleted(callback); break;
            case 1: task.GetAwaiter().UnsafeOnCompleted(callback); break;
            case 2: ((Task)task).GetAwaiter().OnCompleted(callback); break;
            case 3: ((Task)task).GetAwaiter().UnsafeOnCompleted(callback); break;
            case 4: task.ConfigureAwait(false).GetAwaiter().OnCompleted(callback); break;
            case 5: task.ConfigureAwait(true).GetAwaiter().UnsafeOnCompleted(callback); break;
            case 6: ((Task)task).ConfigureAwait(false).GetAwaiter().OnCompleted(callback); break;
            case 7: ((Task)task).ConfigureAwait(false).GetAwaiter().UnsafeOnCompleted(callback); break;
            case 8: Task.Yield().GetAwaiter().OnCompleted(callback); break;
            case 9: Task.Yield().GetAwaiter().UnsafeOnCompleted(callback); break;
            case 10: new ValueTask<int>(task).GetAwaiter().OnCompleted(callback); break;
            case 11: new ValueTask<int>(task).GetAwaiter().UnsafeOnCompleted(callback); break;
            case 12: new ValueTask(task).ConfigureAwait(false).GetAwaiter().OnCompleted(callback); break;
            default: new ValueTask(task).ConfigureAwait(false).GetAwaiter().UnsafeOnCompleted(callback); break;
        }
        Local.Value = 55;
        gate.SetResult(4);
        var result = await done.Task;
        return Local.Value != 55 ? -1 : result;
    }

    public static async Task<int> Run(int x)
    {
        for (var mode = 0; mode < 14; mode++)
            if (await Read(mode) != (mode % 2 == 0 ? 24 : 0)) return -1 - mode;
        var cancel = new CancellationTokenSource();
        Local.Value = 12;
        int value = 0;
        cancel.Token.Register(() => { value = Local.Value; Local.Value = -50; });
        Local.Value = 45;
        cancel.Cancel();
        if (value != 12 || Local.Value != 45) return -15;
        return 1000 + x;
    }
}
