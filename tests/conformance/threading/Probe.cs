[SharpJs.Web.Chunk("threads.js")]
public static class Probe
{
    private static Thread? _child;
    private static void PrivateEntry() { }

    public static bool IsBrowser() => OperatingSystem.IsBrowser();

    public static bool BrowserTarget() =>
        OperatingSystem.IsOSPlatform("Browser") && !OperatingSystem.IsOSPlatform("Linux") &&
        !OperatingSystem.IsWindows() && !OperatingSystem.IsWindowsVersionAtLeast(10) &&
        !OperatingSystem.IsIOS() && !OperatingSystem.IsMacOS() && !OperatingSystem.IsMacCatalyst() &&
        !OperatingSystem.IsAndroid() && !OperatingSystem.IsLinux() && Environment.ProcessorCount == 1;

    public static void Increment()
    {
        var words = Storage.Words;
        var slice = words.AsSpan(10, 4);
        var gate = Storage.Monitor;
        for (int i = 0; i < 3000; ++i)
        {
            Interlocked.Increment(ref words[10]);
            Interlocked.Increment(ref slice[3]);
            lock (gate) words[11]++;
        }
    }

    public static void WaitForCancellation()
    {
        var words = Storage.Words;
        var gate = Storage.Monitor;
        lock (gate)
        {
            lock (gate)
            {
                Volatile.Write(ref words[14], 1);
                try { Monitor.Wait(gate); }
                catch (OperationCanceledException)
                {
                    if (Monitor.IsEntered(gate) && SharpJs.Web.ThreadingRuntime.Current!.IsCancellationRequested)
                        Volatile.Write(ref words[14], 2);
                }
            }
            if (Monitor.IsEntered(gate)) Interlocked.Increment(ref words[14]);
        }
    }

    public static void PropagateCancellation()
    {
        var gate = Storage.Monitor;
        lock (gate)
        {
            Volatile.Write(ref Storage.Words[14], 4);
            Monitor.Wait(gate);
        }
    }

    public static bool TryContended()
    {
        bool taken = false;
        Monitor.TryEnter(Storage.Monitor, 25, ref taken);
        if (taken) Monitor.Exit(Storage.Monitor);
        return taken;
    }

    private static bool CheckTryEnter(object gate)
    {
        bool taken = false;
        Monitor.TryEnter(gate, ref taken);
        if (!taken) return false;
        try { Monitor.TryEnter(gate, 0, ref taken); return false; }
        catch (ArgumentException) { }
        if (!taken) return false;
        Monitor.Exit(gate);
        taken = false;
        try { Monitor.TryEnter(gate, -2, ref taken); return false; }
        catch (ArgumentOutOfRangeException) { }
        if (taken || Monitor.IsEntered(gate)) return false;
        Monitor.TryEnter(gate, TimeSpan.Zero, ref taken);
        if (!taken || !Monitor.TryEnter(gate, TimeSpan.Zero)) return false;
        Monitor.Exit(gate);
        Monitor.Exit(gate);
        return !Monitor.IsEntered(gate);
    }

    public static void Signal(object? state)
    {
        var words = Storage.Words;
        var gate = Storage.Monitor;
        lock (gate)
        {
            words[12] = state is string text && text == "go" &&
                Thread.CurrentThread.ManagedThreadId == Environment.CurrentManagedThreadId ? Environment.CurrentManagedThreadId : -1;
            Monitor.Pulse(gate);
        }
    }

    public static int Run()
    {
        var words = Storage.Words;
        var gate = Storage.Monitor;
        if (!Thread.CurrentThread.IsAlive || !ReferenceEquals(gate, Storage.Monitor)) return -1;
        if (!CheckTryEnter(gate) || !CheckTryEnter(new object())) return -16;
        if (Monitor.IsEntered(gate) || !Monitor.TryEnter(gate) || !Monitor.TryEnter(gate, 0)) return -2;
        try
        {
            Monitor.PulseAll(gate);
            if (Monitor.Wait(gate, 1) || !Monitor.IsEntered(gate) ||
                Monitor.Wait(gate, TimeSpan.Zero) || Monitor.Wait(gate, 0, false) ||
                Monitor.Wait(gate, TimeSpan.Zero, true)) return -3;
            var signal = new Thread(Signal);
            var id = signal.ManagedThreadId;
            if (signal.IsAlive || id == Thread.CurrentThread.ManagedThreadId) return -4;
            try { signal.Join(0); return -5; }
            catch (ThreadStateException) { }
            signal.Start("go");
            if (!signal.IsAlive || signal.Join(0)) return -6;
            if (!Monitor.Wait(gate) || words[12] != id || !Monitor.IsEntered(gate)) return -7;
            if (!signal.Join(5000) || signal.IsAlive || !signal.Join(TimeSpan.Zero)) return -8;
            try { signal.Start(); return -9; }
            catch (ThreadStateException) { }
        }
        finally
        {
            Monitor.Exit(gate);
            Monitor.Exit(gate);
        }
        if (Monitor.IsEntered(gate)) return -10;
        try { Monitor.Pulse(gate); return -11; }
        catch (SynchronizationLockException) { }
        Volatile.Write(ref words[10], 0);
        Volatile.Write(ref words[13], 0);
        Interlocked.Exchange(ref words[11], 0);
        var a = new Thread(Increment);
        var b = new Thread(Increment);
        a.Start();
        b.Start();
        a.Join();
        b.Join();
        int count = Volatile.Read(ref words[10]);
        if (count != 6000 || words[11] != count || Volatile.Read(ref words[13]) != count) return -12;
        if (Interlocked.CompareExchange(ref words[10], -1, 5000) != count ||
            Interlocked.CompareExchange(ref words[10], 1, count) != count ||
            Interlocked.Decrement(ref words[10]) != 0 ||
            Interlocked.Add(ref words[10], count) != count) return -13;
        Span<int> slice = words.AsSpan(10, 2);
        if (Interlocked.Increment(ref slice[1]) != count + 1 || Interlocked.Decrement(ref slice[1]) != count) return -14;
        int[] local = [12];
        if (Interlocked.Add(ref local[0], 8) != 20 || local[0] != 20) return -15;
        return words[10] + words[11];
    }

    public static int MainGuards()
    {
        var gate = Storage.Monitor;
        lock (gate)
        {
            try { Monitor.Wait(gate, 0); return -1; }
            catch (NotSupportedException) { }
            var signal = new Thread(Signal);
            _child = signal;
            signal.Start("go");
            try { signal.Join(); return -2; }
            catch (NotSupportedException) { }
        }
        try { new Thread(Signal).Start(new object()); return -3; }
        catch (NotSupportedException) { }
        int seen = 0;
        try { new Thread(() => seen++).Start(); return -4; }
        catch (NotSupportedException) { }
        try { new Thread(PrivateEntry).Start(); return -5; }
        catch (NotSupportedException) { }
        return seen;
    }

    public static bool JoinedAfterUninstall() => _child != null && !_child.IsAlive && _child.Join(10);
}
