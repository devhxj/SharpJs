using System;
using System.Threading.Tasks;
using System.Threading.Tasks.Sources;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    private sealed class Source(int value) : IValueTaskSource<int>
    {
        public int Log;
        public int Flags = -1;
        public bool CompleteOnRegister;
        public object State => state;
        private Action<object> callback;
        private object state;
        private ValueTaskSourceStatus status;
        private bool consumed;

        public void Complete(ValueTaskSourceStatus result)
        {
            status = result;
            callback?.Invoke(state);
        }

        ValueTaskSourceStatus IValueTaskSource<int>.GetStatus(short token)
        {
            if (token != -17) throw new ArgumentException();
            Log = Log * 10 + 1;
            return status;
        }

        void IValueTaskSource<int>.OnCompleted(Action<object> continuation, object context, short token,
            ValueTaskSourceOnCompletedFlags flags)
        {
            if (token != -17 || callback != null) throw new InvalidOperationException();
            Log = Log * 10 + 2;
            Flags = (int)flags;
            callback = continuation;
            state = context;
            if (CompleteOnRegister) Complete(ValueTaskSourceStatus.Succeeded);
        }

        int IValueTaskSource<int>.GetResult(short token)
        {
            if (token != -17) throw new ArgumentException();
            Log = Log * 10 + 3;
            if (consumed || status == ValueTaskSourceStatus.Pending) throw new InvalidOperationException();
            consumed = true;
            if (status == ValueTaskSourceStatus.Canceled) throw new OperationCanceledException();
            if (status == ValueTaskSourceStatus.Faulted) throw new FormatException();
            return value;
        }
    }

    private static async Task<int> Await(ValueTask<int> task, bool configure)
    {
        if (configure) return await task.ConfigureAwait(false);
        return await task;
    }

    private static int continuations;

    private static bool Register(int mode)
    {
        var source = new Source(mode);
        var task = new ValueTask<int>(source, -17);
        continuations = 0;
        Action callback = () => continuations++;
        switch (mode)
        {
            case 0: task.GetAwaiter().OnCompleted(callback); break;
            case 1: task.GetAwaiter().UnsafeOnCompleted(callback); break;
            case 2: task.ConfigureAwait(false).GetAwaiter().OnCompleted(callback); break;
            default: task.ConfigureAwait(false).GetAwaiter().UnsafeOnCompleted(callback); break;
        }
        var expected = (mode < 2 ? ValueTaskSourceOnCompletedFlags.UseSchedulingContext : 0)
            | ((mode & 1) == 0 ? ValueTaskSourceOnCompletedFlags.FlowExecutionContext : 0);
        if (source.Log != 2 || source.Flags != (int)expected || !ReferenceEquals(callback, source.State) || continuations != 0)
            return false;
        source.Complete(ValueTaskSourceStatus.Succeeded);
        return continuations == 1 && source.Log == 2 && task.GetAwaiter().GetResult() == mode;
    }

    public static async Task<int> Run(int x)
    {
        var source = new Source(x);
        var task = new ValueTask<int>(source, -17);
        if (source.Log != 0 || task.IsCompleted) return -1;
        bool configure = (x & 1) == 0;
        var waiting = Await(task, configure);
        if (source.Log != 112 || source.Flags != (configure ? 0 : 1)) return -2;
        source.Complete(ValueTaskSourceStatus.Succeeded);
        if (await waiting != x || source.Log != 1123) return -3;
        try { _ = task.Result; return -4; }
        catch (InvalidOperationException) { }
        if (source.Log != 11233) return -5;

        source = new Source(x + 1);
        task = new ValueTask<int>(source, -17);
        var preserved = task.Preserve();
        if (source.Log != 12 || source.Flags != 0 || preserved.IsCompleted) return -6;
        source.Complete(ValueTaskSourceStatus.Succeeded);
        if (await preserved != x + 1 || preserved.Result != x + 1 || source.Log != 1213) return -7;

        source = new Source(x + 2);
        source.Complete(ValueTaskSourceStatus.Succeeded);
        task = new ValueTask<int>(source, -17);
        if (!task.IsCompletedSuccessfully || task.Result != x + 2 || source.Log != 13) return -8;
        try { _ = new ValueTask<int>(source, 1).IsCompleted; return -9; }
        catch (ArgumentException) { }
        source = new Source(x);
        source.Complete(ValueTaskSourceStatus.Canceled);
        task = new ValueTask<int>(source, -17);
        if (!task.IsCanceled || !task.AsTask().IsCanceled || source.Log != 113) return -10;
        source = new Source(x);
        task = new ValueTask<int>(source, -17);
        var error = task.AsTask();
        source.Complete(ValueTaskSourceStatus.Faulted);
        try { await error; return -11; }
        catch (FormatException) { }
        if (!task.IsFaulted || !error.IsFaulted || source.Log != 12131) return -12;
        // The source can win the race between IsCompleted and registration.
        source = new Source(x) { CompleteOnRegister = true };
        task = new ValueTask<int>(source, -17);
        if (await task.ConfigureAwait(false) != x || source.Log != 123 || source.Flags != 0) return -13;
        for (int i = 0; i < 4; i++) if (!Register(i)) return -14 - i;
        // Task-backed awaiters must notify on both completion paths without passing the result to Action.
        var notified = new TaskCompletionSource<int>();
        var origin = new TaskCompletionSource<int>();
        var backed = new ValueTask<int>(origin.Task);
        backed.GetAwaiter().OnCompleted(() => notified.SetResult(x + 1));
        if (notified.Task.IsCompleted) return -18;
        origin.SetResult(x);
        if (await notified.Task != x + 1 || backed.Result != x) return -19;
        var failure = new TaskCompletionSource<int>();
        var fault = ValueTask.FromException<int>(new FormatException());
        fault.ConfigureAwait(false).GetAwaiter().UnsafeOnCompleted(() => failure.SetResult(x));
        if (await failure.Task != x) return -20;
        try { _ = fault.Result; return -21; }
        catch (FormatException) { }
        try { ValueTask.FromResult(x).GetAwaiter().OnCompleted(null); return -22; }
        catch (ArgumentNullException argument) { if (argument.ParamName != "continuation") return -23; }
        return x + 500;
    }
}
