using System.Runtime.CompilerServices;

public static partial class Scheduling
{
    private sealed class Dispatcher : SynchronizationContext
    {
        public int Starts;
        public int Ends;
        public int Posts;
        public int Errors;
        public int Value;
        private readonly Queue<Action> _pending = new();
        public override void OperationStarted() => Starts++;
        public override void OperationCompleted() => Ends++;
        public override void Post(SendOrPostCallback callback, object? argument)
        {
            Posts++;
            _pending.Enqueue(() => callback(argument));
        }

        internal void Drain()
        {
            while (_pending.Count > 0)
            {
                try { _pending.Dequeue()(); }
                catch (InvalidOperationException) { Errors++; }
            }
        }
    }

    private readonly struct ResumeVia(Dispatcher context) : INotifyCompletion
    {
        public bool IsCompleted => false;
        public ResumeVia GetAwaiter() => this;
        public void OnCompleted(Action continuation) => context.Post(_ => continuation(), null);
        public void GetResult() { }
    }

    private static async void Fire(Dispatcher context, int mode)
    {
        if (mode == 1) throw new InvalidOperationException();
        if (mode == 2 || mode == 3) await Task.Yield();
        if (mode == 4) await new ResumeVia(context);
        if (mode == 3) throw new InvalidOperationException();
        context.Value = 7;
    }

    public static int VoidCallbacks(int mode)
    {
        var dispatcher = new Dispatcher();
        var previous = SynchronizationContext.Current;
        SynchronizationContext.SetSynchronizationContext(dispatcher);
        try
        {
            if (mode == 5)
            {
                var builder = AsyncVoidMethodBuilder.Create();
                try { builder.SetStateMachine(null!); }
                catch (ArgumentNullException) { dispatcher.Value = 2; }
                builder.SetResult();
            }
            else Fire(dispatcher, mode);
        }
        finally { SynchronizationContext.SetSynchronizationContext(previous); }
        int immediate = dispatcher.Ends;
        dispatcher.Drain();
        return immediate * 100000 + dispatcher.Starts * 10000 + dispatcher.Ends * 1000 +
            dispatcher.Posts * 100 + dispatcher.Errors * 10 + dispatcher.Value;
    }
}
