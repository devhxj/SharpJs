using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SharpJs.Web;

/// <summary>同一程序集同时覆盖直接异步 CIL、普通任务工厂和普通方法。每个断言都在 CoreCLR 和 JS 上执行。</summary>
[Chunk("runtime-async.js")]
public static class RuntimeAsync
{
    public static async Task<int> Results(int x)
    {
        var task = Value(x);
        var alias = task;
        var a = await task;
        var b = await ValueTask.FromResult(a + 1);
        var c = await Value(b).ConfigureAwait(false);
        var d = await ValueTask.FromResult(c + 1).ConfigureAwait(true);
        return Read(alias) + d;
    }

    private static Task<int> Value(int x) => Task.FromResult(x);
    private static int Read(Task<int> task) => task.Result;

    public static async Task<int> Wait(int x)
    {
        await Pause();
        await PauseValue();
        await Task.CompletedTask.ConfigureAwait(false);
        await ValueTask.CompletedTask.ConfigureAwait(false);
        return x;
    }

    private static async Task Pause() => await Task.Yield();
    private static async ValueTask PauseValue() => await Task.CompletedTask;

    public static async Task<int> Yield(int x)
    {
        await Task.Yield();
        return x + 1;
    }

    public static async Task<int> Observe(int x)
    {
        var before = Completed(x);
        var ready = before.IsCompletedSuccessfully;
        var pending = new TaskCompletionSource<int>();
        var next = Twice(pending.Task);
        var waiting = !next.IsCompleted;
        pending.SetResult(x);
        return (ready ? 100 : 0) + (waiting ? 10 : 0) + await next + await before;
    }

    private static async Task<int> Completed(int x) => await Value(x);
    private static async ValueTask<int> Twice(Task<int> task) => 2 * await task.ConfigureAwait(false);

    public static async Task<int> Failure(bool cancel)
    {
        var failed = Fail(cancel);
        try
        {
            return await failed;
        }
        catch (OperationCanceledException) { return failed.IsCanceled ? 1 : -1; }
        catch (InvalidOperationException) { return failed.IsFaulted ? 2 : -2; }
    }

    private static async Task<int> Fail(bool cancel)
    {
        await Task.Yield();
        if (cancel) throw new OperationCanceledException();
        throw new InvalidOperationException();
    }

    public static async Task<int> Nested(int x)
    {
        var source = new TaskCompletionSource<int>();
        var pending = source.Task;
        var inner = await Outer(pending);
        if (!ReferenceEquals(pending, inner) || inner.IsCompleted) return -1;
        source.SetResult(x);
        return await inner;
    }

    private static async Task<Task<int>> Outer(Task<int> task)
    {
        await Task.Yield();
        return task;
    }

    private sealed class Gate
    {
        public Action? Resume;
        public int State;
        public void Signal()
        {
            State += 10;
            Resume!();
        }
    }

    private readonly struct Safe(Gate gate) : INotifyCompletion
    {
        public Safe GetAwaiter() => this;
        public bool IsCompleted => false;
        public void OnCompleted(Action continuation) { gate.State += 2; gate.Resume = continuation; }
        public int GetResult() => gate.State;
    }

    private sealed class Critical(Gate gate) : ICriticalNotifyCompletion
    {
        public Critical GetAwaiter() => this;
        public bool IsCompleted => false;
        void INotifyCompletion.OnCompleted(Action continuation) => throw new InvalidOperationException();
        public void UnsafeOnCompleted(object ignored) => throw new InvalidOperationException();
        void ICriticalNotifyCompletion.UnsafeOnCompleted(Action continuation)
        {
            gate.State += 5;
            gate.Resume = continuation;
        }
        public int GetResult() => gate.State;
    }

    private static async Task<int> WaitSafe(Gate gate) => await new Safe(gate);
    private static async Task<int> WaitCritical(Gate gate) => await new Critical(gate);

    private readonly struct Fault(Gate gate, bool completed) : INotifyCompletion
    {
        public Fault GetAwaiter() => this;
        public bool IsCompleted => completed;
        public void OnCompleted(Action continuation)
        {
            gate.State++;
            gate.Resume = continuation;
        }
        public int GetResult()
        {
            gate.State += 100;
            throw new FormatException();
        }
    }

    private static async Task<int> HandleFault(Gate gate, bool completed)
    {
        try { return await new Fault(gate, completed); }
        catch (FormatException) { return gate.State; }
        finally { gate.State += 1000; }
    }

    // 立即抛错和挂起后抛错都要在原 try 内调用 GetResult，且 finally 只能执行一次。
    public static async Task<int> ResumeFault(bool completed)
    {
        var gate = new Gate();
        var task = HandleFault(gate, completed);
        if (task.IsCompleted != completed) return -1;
        if (!completed) gate.Signal();
        var value = await task;
        return gate.State == value + 1000 ? value : -2;
    }

    // 等待对象由用户定义，实际注册和取结果仍使用框架等待器。
    private readonly struct Forward(Task<int> task)
    {
        public TaskAwaiter<int> GetAwaiter() => task.GetAwaiter();
    }

    private static async Task<int> WaitForward(Task<int> task) => 1 + await new Forward(task);

    public static async Task<int> Forwarded(int x)
    {
        var source = new TaskCompletionSource<int>();
        var waiting = WaitForward(source.Task);
        if (waiting.IsCompleted) return -1;
        source.SetResult(x);
        var first = await waiting;
        var second = await new Forward(source.Task);
        return first * 10 + second;
    }

    private static bool Mark(ref int value)
    {
        value += 5;
        return false;
    }

    public static async Task<int> Order(int x)
    {
        int a = await Task.FromResult(x).ConfigureAwait(Mark(ref x));
        int b = await new ValueTask<int>(x++).ConfigureAwait(Mark(ref x));
        await ValueTask.CompletedTask.ConfigureAwait(Mark(ref x));
        await Task.CompletedTask.ConfigureAwait(Mark(ref x));
        return a * 1000 + b * 100 + x;
    }

    private static bool ThrowOption() => throw new FormatException();

    public static async Task<int> ThrowingOption(int x)
    {
        try
        {
            return await Task.FromResult(x++).ConfigureAwait(ThrowOption());
        }
        catch (FormatException) { return x + 10; }
    }

    public static async Task<int> Custom(int x)
    {
        var gate = new Gate();
        var a = WaitSafe(gate);
        if (a.IsCompleted || gate.State != 2) return -1;
        gate.Signal();
        var first = await a;
        var b = WaitCritical(gate);
        if (b.IsCompleted || gate.State != 17) return -2;
        gate.Signal();
        return x + first + await b;
    }

    private sealed class Counter(int initial)
    {
        public int Value = initial;
        public async Task<int> Next()
        {
            await Task.Yield();
            return ++Value;
        }
    }

    public static async Task<int> Branch(int x)
    {
        var counter = new Counter(0);
        if (x > 0 && await counter.Next() == 1)
            x += await counter.Next();
        var step = x < 0 ? await counter.Next() : 3;
        while (counter.Value < 5 && await counter.Next() < 4) step++;
        return step * 100 + counter.Value * 10 + x;
    }

    private static async Task<T> Echo<T>(T value)
    {
        await Task.Yield();
        return value;
    }

    public static async Task<int> Identity(int x)
    {
        object task = Echo(x);
        if (task is not Task<int> typed || task is Task<string>) return -1;
        var flag = await Echo(x != 0);
        var letter = await Echo('A');
        return (flag ? letter : 0) + await typed;
    }

    private struct Pair
    {
        public int Value;
        public async Task<int> Read(Task<int> input)
        {
            var delta = await input;
            return Value + delta;
        }
    }

    public static async Task<int> Copy(int x)
    {
        var pair = new Pair { Value = 7 };
        var source = new TaskCompletionSource<int>();
        var pending = pair.Read(source.Task);
        pair.Value = 19;
        source.SetResult(x);
        var saved = await Echo(pair);
        pair.Value = 31;
        return saved.Value + await pending;
    }

    public static async Task<int> Protected(int x)
    {
        var state = 0;
        try
        {
            state = await Yield(x);
            if (x < 0) throw new InvalidOperationException();
        }
        catch (InvalidOperationException) { state += 5; }
        finally { state += await Value(7); }
        return state;
    }
}
