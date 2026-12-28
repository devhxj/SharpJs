using System.Runtime.CompilerServices;
using SharpJs.Web;
using Range = System.Range;

[ESModule("decimals.js")]
public static class DecimalOps
{
    public static decimal Zero() => decimal.Zero;
    private static T Empty<T>() where T : struct => default;
    public static decimal DefaultValue() => Empty<decimal>();
    public static decimal One() => decimal.One;
    public static decimal MinusOne() => decimal.MinusOne;
    public static decimal MinValue() => decimal.MinValue;
    public static decimal MaxValue() => decimal.MaxValue;
    public static decimal NewInt(int value) => new decimal(value);
    public static decimal NewLong(long value) => new decimal(value);
    public static decimal NewUInt(uint value) => new decimal(value);
    public static decimal NewULong(ulong value) => new decimal(value);
    public static decimal FromLong(long value) => value;
    public static decimal FromUInt(uint value) => value;
    public static decimal FromULong(ulong value) => value;
    public static string Parts(int lo, int mid, int hi, bool negative, int scale)
    {
        var value = new decimal(lo, mid, hi, negative, (byte)scale);
        return value.ToString();
    }
    public static decimal Add(decimal a, decimal b) => a + b;
    public static decimal Sub(decimal a, decimal b) => a - b;
    public static decimal Mul(decimal a, decimal b) => a * b;
    public static decimal Div(decimal a, decimal b) => a / b;
    public static string DivideText(decimal a, decimal b) => (a / b).ToString();
    public static decimal Neg(decimal a) => -a;
    public static decimal AddMaxOverflow()
    {
        var max = decimal.MaxValue;
        return max + decimal.One;
    }
    public static int ToInt(decimal a) => (int)a;
    public static long ToLong(decimal a) => (long)a;
    public static double ToDouble(decimal a) => (double)a;
    public static decimal FromInt(int a) => a;
    public static string ToText(decimal a) => a.ToString();

    public static string Compare(decimal a, decimal b)
    {
        var eq = a == b ? "1" : "0";
        var lt = a < b ? "1" : "0";
        var gt = a > b ? "1" : "0";
        var ne = a != b ? "1" : "0";
        var le = a <= b ? "1" : "0";
        var ge = a >= b ? "1" : "0";
        return string.Concat(string.Concat(eq, lt, gt), string.Concat(ne, le, ge));
    }

    public static string LiteralExact()
    {
        var d = 0.1m + 0.2m;
        return d == 0.3m ? d.ToString() : "bad";
    }
}

[ESModule("async-ext.js")]
public static class AsyncExt
{
    public static int TaskStates()
    {
        using var source = new CancellationTokenSource();
        source.Cancel();
        Task canceled = Task.Delay(5, source.Token);
        Task failure = Task.FromException(new InvalidOperationException());
        Task all = Task.WhenAll(new Task[] { canceled, failure });
        return (canceled.IsCanceled ? 1 : 0) + (all.IsFaulted ? 2 : 0)
            + (all.IsCompleted ? 4 : 0) + (Task.CompletedTask.IsCompletedSuccessfully ? 8 : 0);
    }

    // default(CancellationTokenRegistration) and new CancellationTokenRegistration() both compile to initobj.
    // The empty registration can be disposed repeatedly without effect and does not disturb a later registration.
    public static int RegistrationDefault()
    {
        CancellationTokenRegistration d = default;
        CancellationTokenRegistration n = new CancellationTokenRegistration();
        d.Dispose();
        d.Dispose();
        n.Dispose();
        using var source = new CancellationTokenSource();
        var hits = 0;
        CancellationTokenRegistration real = source.Token.Register(() => hits++);
        source.Cancel();
        real.Dispose();
        return hits * 10 + (source.IsCancellationRequested ? 1 : 0);
    }

    public static async ValueTask<int> ValueTaskSync(int x)
    {
        return await new ValueTask<int>(x + 1);
    }

    public static async ValueTask<int> ValueTaskYield(int x)
    {
        await Task.Yield();
        return x * 2;
    }

    public static async ValueTask ValueTaskVoid()
    {
        await new ValueTask();
        await Task.Yield();
    }

    public static async ValueTask<int> ValueTaskFromTask(int x)
    {
        return await new ValueTask<int>(DelayedValue(x));
    }

    public static async Task<int> ConfigureAwaitFalse(int x)
    {
        await Task.Delay(1).ConfigureAwait(false);
        var v = await Task.FromResult(x + 5).ConfigureAwait(false);
        return v * 2;
    }

    public static async Task<int> ConfigureValueTask(int value)
    {
        await new ValueTask(Task.Delay(1)).ConfigureAwait(false);
        var first = await ValueTask.FromResult(value).ConfigureAwait(true);
        return await new ValueTask<int>(DelayedValue(first + 1)).ConfigureAwait(false);
    }

    public static async ValueTask FailVoidValueTask()
    {
        await Task.Yield();
        throw new InvalidOperationException("void");
    }

    public static async ValueTask<int> FailValueTask()
    {
        await Task.Yield();
        throw new ArgumentException("generic");
    }

    public static async Task<int> WhenAllSum(int a, int b)
    {
        var tasks = new Task<int>[2];
        tasks[0] = DelayedValue(a);
        tasks[1] = DelayedValue(b);
        var results = await Task.WhenAll(tasks);
        return results[0] + results[1];
    }

    public static async Task<int> WhenAllVoidTasks()
    {
        var values = new int[2];
        Task[] tasks = [StoreLater(values, 0, 19), StoreLater(values, 1, 23)];
        await Task.WhenAll(tasks);
        return values[0] + values[1];
    }

    private static async Task StoreLater(int[] values, int index, int value)
    {
        await Task.Delay(1);
        values[index] = value;
    }

    public static async Task<int> WhenAllArrays()
    {
        Task<int[]>[] tasks = [Task.FromResult(new int[] { 19 }), Task.FromResult(new int[] { 23 })];
        var result = await Task.WhenAll(tasks);
        return result[0][0] + result[1][0];
    }

    public static async Task<int> WhenAllWaitsForSibling()
    {
        var values = new int[1];
        Task[] tasks = [FailAsync(), StoreLater(values, 0, 42)];
        try { await Task.WhenAll(tasks); }
        catch (InvalidOperationException) { return values[0]; }
        return -1;
    }

    public static async Task<int> WhenAllRejects()
    {
        var tasks = new Task<int>[2];
        tasks[0] = DelayedValue(10);
        tasks[1] = FailAsync();
        var results = await Task.WhenAll(tasks);
        return results[0] + results[1];
    }

    private static async Task<int> DelayedValue(int x)
    {
        await Task.Yield();
        return x;
    }

    private static async Task<int> FailAsync()
    {
        await Task.Yield();
        throw new InvalidOperationException("whenall-fail");
    }
}

[ESModule("task-probes.js")]
public static class TaskProbes
{
    public static ValueTask<int> DefaultNumber() => default;
    public static ValueTask<long> DefaultLong() => default;
    public static ValueTask<string?> DefaultText() => default;

    public static ValueTask<int> NullTask() => new((Task<int>)null!);

    public static bool DelayCompleted(int milliseconds) => Task.Delay(milliseconds).GetAwaiter().IsCompleted;

    public static bool EmptyWhenAll() => Task.WhenAll(new Task[0]).GetAwaiter().IsCompleted;
    public static bool CompletedWhenAll() => Task.WhenAll(new Task<int>[] { Task.FromResult(1) }).GetAwaiter().IsCompleted;
    public static Task NullTasks() => Task.WhenAll((Task[])null!);
    public static Task NullElement() => Task.WhenAll(new Task[1]);

    public static Task<int> ManualResume(int kind)
    {
        var machine = new ResumeProbe();
        // Materialize the builder's lazy task before another thread can call SetResult.
        var completion = machine.Completion.Task;
        var awaiter = Task.Yield().GetAwaiter();
        switch (kind)
        {
            case 0:
                var task = AsyncTaskMethodBuilder.Create();
                task.SetStateMachine(machine);
                task.AwaitOnCompleted(ref awaiter, ref machine);
                break;
            case 1:
                var result = AsyncTaskMethodBuilder<int>.Create();
                result.SetStateMachine(machine);
                result.AwaitOnCompleted(ref awaiter, ref machine);
                break;
            case 2:
                var valueTask = AsyncValueTaskMethodBuilder.Create();
                valueTask.SetStateMachine(machine);
                valueTask.AwaitOnCompleted(ref awaiter, ref machine);
                break;
            default:
                var valueResult = AsyncValueTaskMethodBuilder<int>.Create();
                valueResult.SetStateMachine(machine);
                valueResult.AwaitOnCompleted(ref awaiter, ref machine);
                break;
        }
        return completion;
    }

    private sealed class ResumeProbe : IAsyncStateMachine
    {
        public AsyncTaskMethodBuilder<int> Completion = AsyncTaskMethodBuilder<int>.Create();
        public void MoveNext() => Completion.SetResult(42);
        public void SetStateMachine(IAsyncStateMachine stateMachine) { }
    }

    public static int StartExplicit()
    {
        var machine = new Counter<int>();
        var builder = AsyncTaskMethodBuilder.Create();
        builder.Start(ref machine);
        machine.MoveNext();
        return machine.Count;
    }

    private struct Counter<T> : IAsyncStateMachine
    {
        public int Count;
        void IAsyncStateMachine.MoveNext() => Count = Count * 10 + 4;
        public void MoveNext() => Count = Count * 10 + 2;
        public void SetStateMachine(IAsyncStateMachine stateMachine) { }
    }

    public static Task<int> ResumeExplicit()
    {
        var machine = new ExplicitProbe();
        var completion = machine.Completion.Task;
        machine.MoveNext();
        var awaiter = Task.Yield().GetAwaiter();
        var builder = AsyncTaskMethodBuilder.Create();
        builder.AwaitUnsafeOnCompleted(ref awaiter, ref machine);
        return completion;
    }

    private sealed class ExplicitProbe : IAsyncStateMachine
    {
        public AsyncTaskMethodBuilder<int> Completion = AsyncTaskMethodBuilder<int>.Create();
        private int _count;
        public void MoveNext() => _count += 40;
        void IAsyncStateMachine.MoveNext() => Completion.SetResult(_count + 2);
        public void SetStateMachine(IAsyncStateMachine stateMachine) { }
    }

    public static int StartPolymorphic()
    {
        MachineBase machine = new DerivedMachine();
        var builder = AsyncTaskMethodBuilder.Create();
        builder.Start(ref machine);
        IAsyncStateMachine contract = machine;
        builder.Start(ref contract);
        return machine.Count;
    }

    private class MachineBase : IAsyncStateMachine
    {
        public int Count;
        public void MoveNext() => Count++;
        public void SetStateMachine(IAsyncStateMachine stateMachine) { }
    }

    private sealed class DerivedMachine : MachineBase, IAsyncStateMachine
    {
        void IAsyncStateMachine.MoveNext() => Count += 21;
    }
}

internal struct RangePoint
{
    public int X;
}

[ESModule("ranges.js")]
public static class Ranges
{
    public static int FillWindow()
    {
        int[] data = [1, 2, 3, 4];
        new Span<int>(data, 1, 2).Fill(7);
        return data[0] * 1000 + data[1] * 100 + data[2] * 10 + data[3];
    }

    public static int CopyWindow()
    {
        int[] data = [1, 2, 3, 4];
        Span<int> all = data;
        all[..3].CopyTo(all[1..]);
        return data[1] * 100 + data[2] * 10 + data[3];
    }

    public static int CopyTextWindow()
    {
        char[] pair = new char[2];
        "A😀Z".AsSpan(1, 2).CopyTo(pair);
        return pair[0] * 100 + pair[1];
    }

    public static int TryCopyWindow()
    {
        int[] data = [1, 2, 3, 4];
        Span<int> all = data;
        return all.TryCopyTo(all[1..]) ? -1 : data[1];
    }

    public static int TryCopyReadOnlyWindow()
    {
        int[] data = [1, 2, 3, 4];
        ReadOnlySpan<int> all = data;
        return all[1..].TryCopyTo(data) ? data[0] * 100 + data[1] * 10 + data[2] : -1;
    }

    public static int MutableWindow()
    {
        var data = new int[4];
        var all = new Span<int>(data);
        var pair = new Span<int>(data, 1, 2);
        var slice = all.Slice(1).Slice(0, 2);
        pair[0] = 19;
        slice[1] = 23;
        var copy = slice.ToArray();
        pair[0] = 0;
        return slice.IsEmpty ? -1 : slice.Length * 100 + copy[0] + pair[1];
    }

    public static int ReadOnlyWindow()
    {
        var data = new int[2];
        data[1] = 42;
        var span = new ReadOnlySpan<int>(data);
        return span.Slice(1)[0];
    }

    public static int SharedView()
    {
        Span<int> writable = new int[2];
        ReadOnlySpan<int> view = writable;
        writable[1] = 42;
        return view[1];
    }

    public static string CharWindow()
    {
        Span<char> letters = new char[2];
        letters[0] = 'o';
        letters[1] = 'k';
        return letters.ToString();
    }

    public static bool EmptyWindows()
    {
        Span<int> writable = default;
        ReadOnlySpan<int> view = default;
        return writable.IsEmpty && view.IsEmpty;
    }

    public static char StringFromEnd(string s) => s[^1];

    public static char StringCharAt(string s, int i) => s[i];

    public static string StringRange(string s) => s[1..^1];

    public static char CharFromStringSpan(string s, int i)
    {
        ReadOnlySpan<char> span = s;
        return span[i];
    }

    public static string SliceStringSpan(string s, int start, int len)
    {
        ReadOnlySpan<char> span = s.AsSpan(start, len);
        return span.ToString();
    }

    public static string SliceStringSpan1(string s, int start)
    {
        var span = s.AsSpan(start);
        return new string(span);
    }

    public static int CharSpanSliceAndToArray(string s)
    {
        var arr = s.AsSpan(1, 3).Slice(1, 2).ToArray();
        return arr[0] * 1000 + arr[1];
    }

    public static string CharSpanNullEmpty()
    {
        string? nil = null;
        var sp = nil.AsSpan();
        return sp.IsEmpty ? string.Concat("empty:", new string(sp)) : "bad";
    }

    public static int ArrayFromEnd()
    {
        var arr = new int[4];
        arr[0] = 10;
        arr[1] = 20;
        arr[2] = 30;
        arr[3] = 42;
        return arr[^1];
    }

    public static int ArrayRange()
    {
        var arr = new int[5];
        for (var i = 0; i < arr.Length; i++) arr[i] = (i + 1) * 10;
        var sub = arr[1..^1];
        return sub.Length * 1000 + sub[0] + sub[1] + sub[2];
    }

    public static int ArrayRangeOutOfRange()
    {
        var arr = new int[3];
        var sub = arr[2..1];
        return sub.Length;
    }

    public static int StructArrayRangeIsolated()
    {
        var arr = new RangePoint[3];
        arr[0].X = 1;
        arr[1].X = 2;
        arr[2].X = 3;
        var sub = arr[1..3];
        sub[0].X = 99;
        return arr[1].X * 100 + sub[0].X;
    }

    public static int SpanRangeSum()
    {
        var arr = new int[5];
        for (var i = 0; i < arr.Length; i++) arr[i] = i + 1;
        ReadOnlySpan<int> s = arr;
        var sub = s[1..^1];
        return sub[0] + sub[^1];
    }

    public static string RangeWithVars(string s, int start, int endFromBack)
    {
        Index i1 = start;
        Index i2 = ^endFromBack;
        Range r = i1..i2;
        return s[r];
    }

    public static int IndexNegativeThrows(int v)
    {
        Index idx = v;
        return idx.Value;
    }

    public static int IndexAndRangeProps()
    {
        var arr = new int[3];
        arr[0] = 4;
        arr[1] = 5;
        arr[2] = 6;
        var copy = arr[Range.All];
        var st = Index.Start;
        var en = Index.End;
        return copy.Length * 100 + (st.IsFromEnd ? 10 : 0) + (en.IsFromEnd ? 1 : 0) + st.Value + en.Value;
    }

    // default(Range) and new Range() both compile to initobj and must stay 0..0, unlike Range.All (0..^0).
    // Only mapped members are observed: Start, End, GetOffset, IsFromEnd and Value.
    public static int RangeDefault()
    {
        Range d = default;
        Range n = new Range();
        Range all = Range.All;
        int Describe(Range r) => r.Start.GetOffset(7) * 1000 + r.End.GetOffset(7) * 100 + (r.Start.IsFromEnd ? 10 : 0) + (r.End.IsFromEnd ? 1 : 0);
        return Describe(d) * 100000 + Describe(n) * 1000 + Describe(all) + n.End.Value * 10;
    }
}
