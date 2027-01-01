using SharpJs.Web;

internal delegate int BinaryOp(int a, int b);

internal struct Counter
{
    public int Value;
    public int Add(int amount) => Value += amount;
}

internal sealed class Multiplier
{
    private readonly int _factor;
    public Multiplier(int factor) => _factor = factor;
    public int Apply(int x) => x * _factor;
}

internal class GreetBase
{
    public virtual string Say(string name) => string.Concat("base:", name);
}

internal sealed class GreetSub : GreetBase
{
    public override string Say(string name) => string.Concat("sub:", name);
}

internal sealed class GenericBox<T>
{
    public T Value;
    public GenericBox(T value) => Value = value;
    public T Get() => Value;
    public void Set(T value) => Value = value;
}

internal struct GenericPair<T1, T2>
{
    public T1 First;
    public T2 Second;
    public GenericPair(T1 first, T2 second)
    {
        First = first;
        Second = second;
    }
}

[Chunk("delegates.js")]
public static class Delegates
{
    private static string _log = "";

    private static int Add(int a, int b) => a + b;
    private static int Sub(int a, int b) => a - b;
    private static void LogA() => _log = string.Concat(_log, "A");
    private static void LogB() => _log = string.Concat(_log, "B");

    public static int StaticDelegate(int a, int b)
    {
        BinaryOp op = Add;
        return op(a, b);
    }

    private interface ITransform
    {
        static abstract int Apply(int x);
        static virtual int Default(int x) => x * 2;
    }

    private struct Increment : ITransform
    {
        public static int Apply(int x) => x + 1;
    }

    private struct Decrement : ITransform
    {
        static int ITransform.Apply(int x) => x - 1;
    }

    private static Func<int, int> Bind<T>() where T : ITransform => new Func<int, int>(T.Apply);
    private static Func<int, int> BindDefault<T>() where T : ITransform => new Func<int, int>(T.Default);

    public static int StaticInterfaceTarget(int x) => Bind<Decrement>()(x);
    public static bool DifferentImplementations() => Bind<Increment>() == Bind<Decrement>();
    public static bool SameImplementation() => Bind<Increment>() == Increment.Apply;
    public static int DefaultInterfaceTarget(int x) => BindDefault<Increment>()(x);
    public static bool SharedDefault() => BindDefault<Increment>() == BindDefault<Decrement>();

    public static double AliasDelegate(double value)
    {
        Func<double, double> root = System.Math.Sqrt;
        return root(value);
    }

    public static double MulticastArguments(double x, double y)
    {
        double observed = 0;
        Func<double, double, double> operation = (a, b) => observed = a * 10 + b;
        operation += System.Math.Pow;
        return operation(x, y) + observed;
    }

    private static int _trace;

    private static int Record(int value) => _trace = _trace * 10 + value;

    private static int Adjust(this string? text, int value) => Record(value + (text is null ? 1 : 2));

    public static int MixedCapture(string? target)
    {
        _trace = 0;
        Func<int, int> plain = Record;
        Func<int, int> bound = target.Adjust;
        var combined = plain + bound;
        combined(1);
        var first = combined - bound;
        var last = combined - plain;
        if ((object?)first != (object)plain || (object?)last != (object)bound) return -1;
        first!(2);
        last!(3);
        return _trace;
    }

    public static int BoxedCounter(int start)
    {
        var counter = new Counter { Value = start };
        Func<int, int> add = counter.Add;
        counter.Value = 7;
        return add(1) * 100 + add(2) * 10 + counter.Value;
    }

    public static int ArrayDimension(int dimension)
    {
        var matrix = new int[2, 5];
        Func<int, int> length = matrix.GetLength;
        try { return length(dimension); }
        catch (IndexOutOfRangeException) { return -1; }
    }

    public static string BoxedCharacter(int code)
    {
        char c = (char)code;
        Func<string> format = c.ToString;
        return format();
    }

    public static int NullableCompare(bool left, bool right)
    {
        Func<int?, int?, int> compare = Nullable.Compare<int>;
        return compare(left ? 4 : null, right ? 4 : null);
    }

    public static int InvokeMethod(int a, int b)
    {
        BinaryOp op = Sub;
        Func<int, int, int> invoke = op.Invoke;
        return invoke(a, b);
    }

    public static int InstanceDelegate(int factor, int x)
    {
        var mult = new Multiplier(factor);
        Func<int, int> fn = mult.Apply;
        return fn(x);
    }

    public static string VirtualDelegate(bool useSub, string name)
    {
        GreetBase g = useSub ? new GreetSub() : new GreetBase();
        Func<string, string> fn = g.Say;
        return fn(name);
    }

    public static int LambdaCapture(int start, int delta)
    {
        var acc = start;
        Func<int, int> add = x =>
        {
            acc += x;
            return acc;
        };
        var first = add(delta);
        var second = add(delta);
        return first + second;
    }

    public static string MulticastCombineAndRemove()
    {
        _log = "";
        Action? handler = LogA;
        handler += LogB;
        handler += LogA;
        handler();
        _log = string.Concat(_log, "|");
        handler -= LogA;
        handler!();
        return _log;
    }

    public static string EnumerateInvocations(int mode)
    {
        _log = "";
        Action first = LogA;
        Action second = LogB;
        Action? source = mode == 0 ? null : first;
        if (mode >= 2)
            source += second + first;
        if (mode == 3)
            source -= first;
        foreach (var item in Delegate.EnumerateInvocationList(source))
        {
            if (!ReferenceEquals(item, first) && !ReferenceEquals(item, second))
                return "lost identity";
            item();
            if (mode == 4)
                source -= item;
        }
        _log = string.Concat(_log, "|");
        source?.Invoke();
        return _log;
    }

    public static bool MismatchedDelegates(bool remove)
    {
        Action<int> numbers = IgnoreNumber;
        Action<string> strings = IgnoreString;
        return (remove ? Delegate.Remove(numbers, strings) : Delegate.Combine(numbers, strings)) is null;
    }

    private static void IgnoreNumber(int number) { }
    private static void IgnoreString(string text) { }

    public static int NullDelegateThrows()
    {
        BinaryOp? op = null;
        return op!(1, 2);
    }

    public static string NullVirtualDelegateThrows()
    {
        GreetBase? g = null;
        Func<string, string> fn = g!.Say;
        return fn("x");
    }

    public static int StaticLambdaCached(int x)
    {
        Func<int, int> sq = static n => n * n;
        return sq(x);
    }

    public static int GenericMethodStaticSwap()
    {
        var a = Identity(42);
        var b = Identity(10);
        return a + b;
    }

    public static string GenericMethodString() => Identity("hello");

    private static T Identity<T>(T value) => value;

    public static int GenericBoxInt(int x)
    {
        var box = new GenericBox<int>(x);
        box.Set(box.Get() + 5);
        return box.Get();
    }

    public static string GenericBoxString(string s)
    {
        var box = new GenericBox<string>(s);
        box.Set(string.Concat(box.Get(), "!"));
        return box.Get();
    }

    public static int GenericPairSum(int a, int b)
    {
        var p = new GenericPair<int, int>(a, b);
        var copy = p;
        copy.First += 10;
        return p.First + copy.First + p.Second;
    }

    public static string GenericPairMixed(int n, string s)
    {
        var p = new GenericPair<int, string>(n, s);
        return p.First == 7 ? string.Concat("ok:", p.Second) : p.Second;
    }

    public static int GenericMethodCallingGenericBox(int x)
    {
        return WrapAndRead(x) + 1;
    }

    private static T WrapAndRead<T>(T value)
    {
        var box = new GenericBox<T>(value);
        return box.Get();
    }
}

[Chunk("async-cases.js")]
public static class AsyncCases
{
    private static string _trace = "";

    private static void Mark(string s) => _trace = string.Concat(_trace, s);

    public static async Task<int> SyncCompleted(int x)
    {
        var v = await Task.FromResult(x);
        return v + 10;
    }

    public static async Task<int> CompletedByDelegate(bool value)
    {
        Func<bool, Task<bool>> complete = Task.FromResult;
        var task = complete(value);
        object result = await task;
        return result is bool flag && flag ? 1 : 0;
    }

    public static async Task<int> YieldAndResume(int x)
    {
        var a = x;
        await Task.Yield();
        a *= 2;
        await Task.Yield();
        return a + 3;
    }

    public static async Task<int> DelayAndResume(int x)
    {
        await Task.Delay(1);
        return x * 3;
    }

    public static async Task<string> OrderTrace()
    {
        _trace = "";
        Mark("1");
        var t = InnerAsync();
        Mark("3");
        await t;
        Mark("5");
        return _trace;
    }

    private static async Task InnerAsync()
    {
        Mark("2");
        await Task.Yield();
        Mark("4");
    }

    public static async Task<string> TryCatchAcrossAwait(bool shouldThrow)
    {
        _trace = "";
        try
        {
            await MaybeFailAsync(shouldThrow);
            Mark("ok");
        }
        catch (InvalidOperationException ex)
        {
            Mark(string.Concat("caught:", ex.Message));
        }
        finally
        {
            Mark(":F");
        }
        return _trace;
    }

    private static async Task MaybeFailAsync(bool shouldThrow)
    {
        await Task.Yield();
        if (shouldThrow) throw new InvalidOperationException("async-boom");
    }

    public static async Task<int> UnhandledAsyncThrows()
    {
        await Task.Yield();
        throw new ArgumentException("async-escape");
    }

    public static async Task<int> LoopAwaitSum(int n)
    {
        var acc = 0;
        for (var i = 1; i <= n; i++)
        {
            await Task.Yield();
            acc += i;
        }
        return acc;
    }

    public static async Task VoidCompleted()
    {
        await Task.CompletedTask;
        await Task.Yield();
    }

    public static async Task<int> ValueTaskCompleted()
    {
        await ValueTask.CompletedTask;
        return 42;
    }

    public static async Task<string> GenericAsyncEchoString(string s)
    {
        await Task.Yield();
        return await EchoGenericAsync(s);
    }

    public static async Task<int> GenericAsyncEchoInt(int n)
    {
        await Task.Yield();
        return await EchoGenericAsync(n);
    }

    private static async Task<T> EchoGenericAsync<T>(T value)
    {
        await Task.Yield();
        return value;
    }

    public static async Task<string> ResumeCleanup(bool fail)
    {
        _trace = "";
        try
        {
            await Task.CompletedTask;
            Mark("A");
            await Task.Yield();
            if (fail) throw new InvalidOperationException("after");
            Mark("B");
        }
        catch (InvalidOperationException)
        {
            Mark("C");
        }
        finally
        {
            Mark("F");
        }
        return _trace;
    }

    private static object? AsObject<T>(T value) => value;

    public static bool NullStringBox(string? value) => AsObject(value) is null;
    public static bool NullIntegerBox(int value) => AsObject(value) is null;
}
