using SharpJs.Web;

[Chunk("task-waiting.js")]
public static class TaskWaiting
{
    public static string Identity()
    {
        var source = new TaskCompletionSource();
        using var cancel = new CancellationTokenSource();
        Task task = source.Task;
        Task same = task.WaitAsync(CancellationToken.None);
        Task waiting = task.WaitAsync(cancel.Token);
        source.SetResult();
        cancel.Cancel();
        var completed = task.WaitAsync(cancel.Token);
        return $"{ReferenceEquals(task, same)}/{ReferenceEquals(task, waiting)}/{ReferenceEquals(task, completed)}/{waiting.IsCompletedSuccessfully}";
    }

    public static async Task<string> Result(int mode)
    {
        var source = new TaskCompletionSource<int>();
        using var cancel = new CancellationTokenSource();
        if (mode == 1) cancel.Cancel();
        var waiting = source.Task.WaitAsync(cancel.Token);
        var peer = source.Task.WaitAsync(CancellationToken.None);
        var failure = new InvalidOperationException("inner");
        if (mode == 2) cancel.Cancel();
        if (mode == 3) source.SetException(failure);
        else if (mode == 4) source.SetCanceled();
        else source.SetResult(42);
        if (mode == 0) cancel.Cancel();
        try
        {
            var result = await waiting;
            return $"value/{result}/{ReferenceEquals(peer, source.Task)}";
        }
        catch (OperationCanceledException error)
        {
            return $"cancel/{waiting.IsCanceled}/{error.CancellationToken == cancel.Token}/{source.Task.IsCompletedSuccessfully}";
        }
        catch (InvalidOperationException error)
        {
            return $"failed/{waiting.IsFaulted}/{ReferenceEquals(error, failure)}";
        }
    }
}
