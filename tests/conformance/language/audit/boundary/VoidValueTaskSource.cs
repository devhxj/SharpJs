using System;
using System.Threading.Tasks;
using System.Threading.Tasks.Sources;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    private sealed class Source : IValueTaskSource
    {
        private Action<object> continuation;
        private object state;
        private bool ready;
        public int Reads, Registrations, Results;
        public int Flags = -1;
        public Exception Failure;

        public void Set()
        {
            ready = true;
            continuation?.Invoke(state);
        }

        public ValueTaskSourceStatus GetStatus(short token)
        {
            if (token != short.MaxValue) throw new ArgumentException();
            Reads++;
            return !ready ? ValueTaskSourceStatus.Pending :
                Failure == null ? ValueTaskSourceStatus.Succeeded : ValueTaskSourceStatus.Faulted;
        }

        public void OnCompleted(Action<object> callback, object context, short token, ValueTaskSourceOnCompletedFlags flags)
        {
            if (token != short.MaxValue || continuation != null) throw new InvalidOperationException();
            Registrations++;
            Flags = (int)flags;
            continuation = callback;
            state = context;
        }

        public void GetResult(short token)
        {
            if (token != short.MaxValue || !ready) throw new InvalidOperationException();
            Results++;
            if (Failure != null) throw Failure;
        }
    }

    private static async Task Wait(ValueTask value, bool capture) => await value.ConfigureAwait(capture);

    private static int continuations;
    private static void Tick() => continuations++;

    private static bool Register(bool capture, bool flow)
    {
        var source = new Source();
        var task = new ValueTask(source, short.MaxValue);
        continuations = 0;
        if (capture)
        {
            if (flow) task.GetAwaiter().OnCompleted(Tick);
            else task.GetAwaiter().UnsafeOnCompleted(Tick);
        }
        else
        {
            if (flow) task.ConfigureAwait(false).GetAwaiter().OnCompleted(Tick);
            else task.ConfigureAwait(false).GetAwaiter().UnsafeOnCompleted(Tick);
        }
        if (source.Reads != 0 || source.Registrations != 1 || continuations != 0 ||
            source.Flags != ((capture ? 1 : 0) | (flow ? 2 : 0))) return false;
        source.Set();
        if (continuations != 1 || source.Results != 0) return false;
        task.GetAwaiter().GetResult();
        return source.Results == 1;
    }

    public static async Task<int> Run(int x)
    {
        try { _ = new ValueTask(null, 0); return -1; }
        catch (ArgumentNullException) { }

        var source = new Source();
        var task = new ValueTask(source, short.MaxValue);
        var copy = task.ConfigureAwait(false);
        var awaiter = copy.GetAwaiter();
        if (source.Reads != 0 || awaiter.IsCompleted || source.Reads != 1 || source.Registrations != 0) return -2;
        bool capture = (x & 1) == 0;
        var waiting = Wait(task, capture);
        if (source.Flags != (capture ? 1 : 0) || source.Reads != 2 || source.Registrations != 1) return -3;
        source.Set();
        await waiting;
        if (source.Results != 1 || source.Reads != 2) return -4;
        // Whether a second read is legal belongs to the source. This one explicitly permits it.
        awaiter.GetResult();
        if (source.Results != 2 || source.Registrations != 1) return -5;

        source = new Source { Failure = new OperationCanceledException() };
        task = new ValueTask(source, short.MaxValue);
        var preserved = task.Preserve();
        source.Set();
        if (!preserved.IsFaulted || preserved.IsCanceled || source.Flags != 0 || source.Results != 1) return -6;
        try { await preserved; return -7; }
        catch (OperationCanceledException error) { if (!ReferenceEquals(error, source.Failure)) return -8; }

        source = new Source();
        source.Set();
        task = new ValueTask(source, short.MaxValue);
        if (!task.IsCompletedSuccessfully || !task.AsTask().IsCompletedSuccessfully ||
            source.Registrations != 0 || source.Results != 1 || source.Reads != 2) return -9;
        if (!Register(true, false) || !Register(true, true) || !Register(false, true) || !Register(false, false)) return -10;
        return x + 600;
    }
}
