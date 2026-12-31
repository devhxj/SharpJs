using System;
using System.Threading;
using System.Threading.Tasks;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    static async Task<int> Load(int x) { await Task.Yield(); return x; }

    // 只有调用方知道任务已经结束。失败和取消分支单独处理，成功时从同一个实例取值。
    static int Read(Task<int> value)
    {
        if (value.IsFaulted) { _ = value.Exception; return -10; }
        return value.IsCanceled ? -20 : value.Result;
    }

    static Task<int> Observe(Task<int> value)
    {
        if (value.IsCompleted) return Task.FromResult(Read(value));
        return value.ContinueWith(t => Read(t), TaskContinuationOptions.ExecuteSynchronously);
    }

    public static async Task<int> Run(int x)
    {
        var done = Task.FromResult(x);
        var copy = done;
        if (copy.Result != x || Task.FromResult(x + 1).Result != x + 1) return -1;
        var choice = x > 0 ? done : Task.FromResult(x + 2);
        if (choice.Result != (x > 0 ? x : x + 2)) return -2;
        var task = Load(x);
        var alias = task;
        await alias.ConfigureAwait(false);
        if (task.Result != x || alias.Result != x) return -3;
        var other = Load(x + 3);
        if (x < 1) await other;
        else await other.ConfigureAwait(true);
        if (other.Result != x + 3) return -4;
        var failure = new InvalidOperationException("failed");
        try { return Task.FromException<int>(failure).Result; }
        catch (AggregateException ex)
        {
            if (ex.InnerExceptions.Count != 1 || ex.InnerException != failure) return -5;
        }
        var token = new CancellationToken(true);
        try { return Task.FromCanceled<int>(token).Result; }
        catch (AggregateException ex)
        {
            if (ex.InnerException is not TaskCanceledException canceled || canceled.CancellationToken != token) return -6;
        }
        var late = Load(x);
        if (!late.IsCompleted) await late;
        if (await Observe(done) != x || await Observe(Task.FromException<int>(failure)) != -10 ||
            await Observe(Task.FromCanceled<int>(token)) != -20) return -7;
        var pending = new TaskCompletionSource<int>();
        var result = Observe(pending.Task);
        if (result.IsCompleted) return -8;
        pending.SetResult(x);
        if (await result != x) return -9;
        return late.Result + 900;
    }
}
