using System.Threading;

[SharpJs.Web.Chunk("shared.js")]
public static class SharedProbe
{
    private static readonly AsyncLocal<int> Ambient = new();

    private class Counter
    {
        internal int Value;
        internal virtual int Read() => Value;
    }

    private struct Pair
    {
        internal int Left;
        internal int Right;
        internal readonly int Sum() => Left + Right;
    }

    private sealed class State : Counter
    {
        internal int Protected;
        internal int Arrived;
        internal bool Ready;
        internal string Text = "initial";
        internal double Fraction = 0.5;
        internal object Gate = new();
        internal State? Next;
        internal Counter? Alias;
        internal Counter? Winner;
        internal Counter?[] Nodes = new Counter?[2];
        internal int[] Numbers = [0, 1];
        internal float[] Singles = [2, -0.0f];
        internal double[] Doubles = [4, 0.25];
        internal Pair Position = new() { Left = 1, Right = 2 };
        internal object Box = 7;
        internal override int Read() => Value + 1;

        internal void Increment()
        {
            for (int i = 0; i < 1000; ++i)
            {
                Interlocked.Increment(ref Value);
                Interlocked.Increment(ref Numbers[0]);
                lock (Gate) Protected++;
            }
        }
    }

    private static void Update(object? argument)
    {
        var state = (State)argument!;
        if (!ReferenceEquals(state, state.Next!.Next) || !ReferenceEquals(state.Alias, state.Next) ||
            !ReferenceEquals(state.Gate, state.Next.Gate) || !ReferenceEquals(state.Nodes[0], state)) return;
        state.Increment();
        var created = new State { Value = 41, Next = state };
        var winner = Interlocked.CompareExchange(ref state.Winner, created, null) ?? created;
        lock (state.Gate)
        {
            state.Nodes[1] = winner;
            state.Text = "你好🌍";
            state.Fraction += 0.25;
            state.Arrived++;
            state.Ready = true;
            Monitor.PulseAll(state.Gate);
        }
    }

    private static void ChangeValues(object? argument)
    {
        var state = (State)argument!;
        var copy = state.Position;
        copy.Left += 10;
        if (state.Position.Sum() != 3 || copy.Sum() != 13 || (int)state.Box != 7) return;
        state.Position = copy;
        state.Box = 42;
        if (Interlocked.CompareExchange(ref state.Singles[1], 2.0f, 0.0f) != 0.0f ||
            Interlocked.CompareExchange(ref state.Singles[1], 3.5f, -0.0f) != 0.0f) return;
        if (Interlocked.Exchange(ref state.Doubles[1], 4.25) != 0.25) return;
        state.Fraction = Interlocked.CompareExchange(ref state.Doubles[1], 1.0, 4.25);
    }

    public static int Share()
    {
        var state = new State();
        state.Nodes[0] = state;
        var next = new State { Next = state, Gate = state.Gate };
        state.Alias = state.Next = next;
        var numbers = state.Numbers;
        var gate = state.Gate;
        var thread = new Thread(Update);
        var other = new Thread(Update);
        // 在持锁时首次发布整张图，原有重入深度和别名必须继续有效。
        lock (gate)
        {
            lock (gate)
            {
                thread.Start(state);
                other.Start(state);
                while (state.Arrived != 2)
                    if (!Monitor.Wait(gate, 10000)) return -1;
                if (!Monitor.IsEntered(gate)) return -2;
            }
            if (!Monitor.IsEntered(gate)) return -3;
        }
        thread.Join();
        other.Join();
        if (!state.Ready || state.Text != "你好🌍" || state.Fraction != 1 ||
            state.Protected != 2000 || numbers[0] != 2000 || numbers[1] != 1 ||
            !ReferenceEquals(state.Winner, state.Nodes[1]) || state.Winner!.Read() != 42 ||
            !ReferenceEquals(((State)state.Winner).Next, state)) return -4;
        var bound = new Thread(state.Increment);
        bound.Start();
        bound.Join();
        int captured = 2;
        var closure = new Thread(() => { captured += 40; state.Next!.Value = captured; });
        closure.Start();
        closure.Join();
        if (captured != 42 || next.Value != captured || state.Protected != 3000 || numbers[0] != 3000) return -5;
        var values = new Thread(ChangeValues);
        values.Start(state);
        values.Join();
        if (state.Position.Sum() != 13 || (int)state.Box != 42 || state.Fraction != 4.25 ||
            state.Singles[0] != 2 || state.Singles[1] != 3.5f || state.Doubles[0] != 4 || state.Doubles[1] != 1) return -6;
        return Volatile.Read(ref state.Value) + next.Read();
    }

    private sealed class Batch
    {
        internal int Complete;
        internal int Sum;
        internal int Faults;
        internal object Gate = new();
    }

    private static void Finish(Batch batch, int expected)
    {
        lock (batch.Gate)
        {
            if (!Thread.CurrentThread.IsThreadPoolThread || Ambient.Value != expected ||
                SynchronizationContext.Current != null) batch.Faults++;
            batch.Sum += expected;
            Ambient.Value = -1;
            SynchronizationContext.SetSynchronizationContext(new SynchronizationContext());
            batch.Complete++;
            Monitor.Pulse(batch.Gate);
        }
    }

    private static void Safe(object? state) => Finish((Batch)state!, 7);
    private static void Unsafe(object? state) => Finish((Batch)state!, 0);
    private static void Typed(Batch state) => Finish(state, 7);
    private static void UnsafeTyped(Batch state) => Finish(state, 0);

    public static int Pool()
    {
        var batch = new Batch();
        int previous = Ambient.Value;
        Ambient.Value = 7;
        try
        {
            lock (batch.Gate)
            {
                for (int i = 0; i < 25; ++i)
                {
                    if (!ThreadPool.QueueUserWorkItem(Safe, batch) ||
                        !ThreadPool.UnsafeQueueUserWorkItem(Unsafe, batch) ||
                        !ThreadPool.QueueUserWorkItem(Typed, batch, false) ||
                        !ThreadPool.UnsafeQueueUserWorkItem(UnsafeTyped, batch, true)) return -1;
                }
                if (!ThreadPool.QueueUserWorkItem(_ => Finish(batch, 7))) return -2;
                Ambient.Value = 9;
                while (batch.Complete < 101)
                    if (!Monitor.Wait(batch.Gate, 10000)) return -3;
            }
            if (batch.Faults != 0 || Ambient.Value != 9) return -4;
            return batch.Sum;
        }
        finally { Ambient.Value = previous; }
    }

    public static int MainWait()
    {
        var words = Storage.Words;
        var gate = Storage.Monitor;
        lock (gate)
        {
            Volatile.Write(ref words[30], 1);
            while (Volatile.Read(ref words[30]) == 1)
                if (!Monitor.Wait(gate, 10000)) return -1;
        }
        var worker = new Thread(() => Volatile.Write(ref Storage.Words[30], 42));
        worker.Start();
        worker.Join();
        return Volatile.Read(ref words[30]);
    }

    // 单工作线程的池也必须让子项取得执行机会。用两个独立条件避免唤醒错误的等待者。
    public static int RecursivePool()
    {
        var batch = new Batch();
        lock (batch.Gate)
        {
            ThreadPool.QueueUserWorkItem(Parent, batch);
            while (batch.Complete == 0)
                if (!Monitor.Wait(batch.Gate, 10000)) return -1;
            return batch.Sum;
        }
    }

    private static void Parent(object? state)
    {
        var batch = (Batch)state!;
        lock (batch)
        {
            ThreadPool.QueueUserWorkItem(Child, batch, true);
            while (batch.Sum == 0)
                if (!Monitor.Wait(batch, 5000)) { batch.Sum = -2; break; }
        }
        lock (batch.Gate)
        {
            batch.Complete++;
            Monitor.Pulse(batch.Gate);
        }
    }

    private static void Child(Batch batch)
    {
        lock (batch)
        {
            batch.Sum = Thread.CurrentThread.IsThreadPoolThread ? 42 : -3;
            Monitor.Pulse(batch);
        }
    }

    public static void FaultPool() => ThreadPool.QueueUserWorkItem(_ => throw new InvalidOperationException("managed pool fault"));

    public static void FaultEntryAndPool()
    {
        FaultPool();
        throw new InvalidOperationException("application entry fault");
    }
}
