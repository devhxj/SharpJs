using System;
using System.Threading.Tasks;

internal static class M10Trace
{
    private static int value;

    public static void Reset() => value = 0;

    public static int Mark(int mark)
    {
        value = value * 10 + mark;
        return value;
    }

    public static int Record(int mark)
    {
        value = value * 10 + mark;
        return mark;
    }

    public static int Value => value;
}

internal sealed class M10RmwTarget
{
    public int Number;
    private int stored;

    public M10RmwTarget(int initial)
    {
        Number = initial;
        stored = initial;
    }

    public int Value
    {
        get
        {
            M10Trace.Mark(1);
            return stored;
        }
        set
        {
            M10Trace.Mark(2);
            stored = value;
        }
    }

    public int ThrowingValue
    {
        get
        {
            M10Trace.Mark(3);
            return stored;
        }
        set
        {
            M10Trace.Mark(4);
            throw new InvalidOperationException("setter");
        }
    }

    public int this[int index]
    {
        get
        {
            M10Trace.Mark(5);
            return index == 0 ? stored : Number;
        }
        set
        {
            M10Trace.Mark(6);
            if (index == 0) stored = value;
            else Number = value;
        }
    }
}

internal sealed class M10Disposable : IDisposable
{
    private readonly int mark;
    private readonly bool fail;

    public M10Disposable(int mark, bool fail = false)
    {
        this.mark = mark;
        this.fail = fail;
    }

    public void Dispose()
    {
        M10Trace.Mark(mark);
        if (fail) throw new InvalidOperationException("dispose");
    }
}

internal sealed class M10Sequence
{
    private readonly int limit;
    private readonly bool failOnDispose;

    public M10Sequence(int limit, bool failOnDispose = false)
    {
        this.limit = limit;
        this.failOnDispose = failOnDispose;
    }

    public M10Cursor GetEnumerator() => new M10Cursor(limit, failOnDispose);
}

internal ref struct M10Cursor
{
    private readonly int limit;
    private readonly bool failOnDispose;
    private int current;

    public M10Cursor(int limit, bool failOnDispose)
    {
        this.limit = limit;
        this.failOnDispose = failOnDispose;
        current = 0;
        M10Trace.Mark(1);
    }

    public int Current => current;

    public bool MoveNext()
    {
        M10Trace.Mark(2);
        return ++current <= limit;
    }

    public void Dispose()
    {
        M10Trace.Mark(9);
        if (failOnDispose) throw new InvalidOperationException("cursor");
    }
}

public static partial class ILSpyAdoption
{
    public static int M10TraceValue() => M10Trace.Value;

    public static int M10FieldReadWrite(int initial, int delta)
    {
        M10Trace.Reset();
        var target = new M10RmwTarget(initial);
        target.Number += M10Trace.Record(delta);
        return target.Number * 10000 + M10Trace.Value;
    }

    public static int M10FieldIncrement(int initial)
    {
        M10Trace.Reset();
        var target = new M10RmwTarget(initial);
        var before = target.Number++;
        var after = ++target.Number;
        return (before * 100 + after) * 10000 + M10Trace.Value;
    }

    public static int M10PropertyReadWrite(int initial, int delta)
    {
        M10Trace.Reset();
        var target = new M10RmwTarget(initial);
        var updated = target.Value += M10Trace.Record(delta);
        return updated * 10000 + M10Trace.Value;
    }

    public static int M10IncrementReadWrite(int initial)
    {
        M10Trace.Reset();
        var target = new M10RmwTarget(initial);
        var before = target.Value++;
        var after = ++target.Value;
        return (before * 100 + after) * 10000 + M10Trace.Value;
    }

    public static int M10IndexerReadWrite(int initial, int index, int delta)
    {
        M10Trace.Reset();
        var target = new M10RmwTarget(initial);
        var updated = target[M10Trace.Record(index)] += M10Trace.Record(delta);
        return updated * 10000 + M10Trace.Value;
    }

    public static int M10ReadWriteThrow(int mode)
    {
        M10Trace.Reset();
        var target = new M10RmwTarget(5);
        try
        {
            target[M10Trace.Record(1)] += M10Trace.Record(2) / mode;
        }
        catch (DivideByZeroException)
        {
            M10Trace.Mark(8);
        }
        catch (InvalidOperationException)
        {
            M10Trace.Mark(9);
        }
        return target.Number * 10000 + M10Trace.Value;
    }

    public static int M10PropertySetterThrow(int mode)
    {
        M10Trace.Reset();
        var target = new M10RmwTarget(5);
        try
        {
            target.ThrowingValue += M10Trace.Record(3) / mode;
        }
        catch (DivideByZeroException)
        {
            M10Trace.Mark(7);
        }
        catch (InvalidOperationException)
        {
            M10Trace.Mark(8);
        }
        return M10Trace.Value;
    }

    public static int M10UsingOrder(bool earlyReturn)
    {
        M10Trace.Reset();
        int result = 0;
        using (var first = new M10Disposable(1))
        {
            using (var second = new M10Disposable(2))
            {
                M10Trace.Mark(3);
                if (earlyReturn)
                {
                    return 7;
                }
                M10Trace.Mark(4);
                result = 8;
            }
        }
        return result * 10000 + M10Trace.Value;
    }

    public static int M10UsingException(bool throwInBody)
    {
        M10Trace.Reset();
        try
        {
            using (var first = new M10Disposable(1))
            {
                using (var second = new M10Disposable(2))
                {
                    M10Trace.Mark(3);
                    if (throwInBody) throw new InvalidOperationException("body");
                    M10Trace.Mark(4);
                }
            }
        }
        catch (InvalidOperationException)
        {
            M10Trace.Mark(9);
        }
        return M10Trace.Value;
    }

    public static int M10UsingDisposeFault(int mode)
    {
        M10Trace.Reset();
        try
        {
            using (var first = new M10Disposable(1))
            {
                using (var second = new M10Disposable(2, mode != 0))
                {
                    M10Trace.Mark(3);
                }
            }
        }
        catch (InvalidOperationException)
        {
            M10Trace.Mark(8);
        }
        return M10Trace.Value;
    }

    public static int M10ForeachEarly(int limit)
    {
        M10Trace.Reset();
        int sum = 0;
        foreach (var item in new M10Sequence(limit))
        {
            M10Trace.Mark(3);
            sum += item;
            if (item == 2) break;
        }
        return sum * 1000000 + M10Trace.Value;
    }

    public static int M10ForeachThrow(bool fail)
    {
        M10Trace.Reset();
        int sum = 0;
        try
        {
            foreach (var item in new M10Sequence(2))
            {
                M10Trace.Mark(3);
                if (fail && item == 1) throw new InvalidOperationException("loop");
                sum += item;
            }
        }
        catch (InvalidOperationException)
        {
            M10Trace.Mark(8);
        }
        return sum * 10000000 + M10Trace.Value;
    }

    public static int M10ForeachDisposeFault(bool failOnDispose)
    {
        M10Trace.Reset();
        int sum = 0;
        try
        {
            foreach (var item in new M10Sequence(1, failOnDispose))
            {
                M10Trace.Mark(3);
                sum += item;
            }
        }
        catch (InvalidOperationException)
        {
            M10Trace.Mark(8);
        }
        return sum * 10000000 + M10Trace.Value;
    }

    public static int M10RecursiveCapture(int count, int seed)
    {
        M10Trace.Reset();
        int total = seed;
        int Walk(int depth)
        {
            if (depth <= 0)
            {
                M10Trace.Mark(9);
                return total;
            }
            total += depth;
            M10Trace.Mark(depth % 10);
            return Walk(depth - 1) + total % 10;
        }
        var result = Walk(count);
        return result * 1000000 + M10Trace.Value;
    }

    public static int M10MutualRecursiveCapture(int count, int seed)
    {
        M10Trace.Reset();
        int total = seed;
        int EvenStep(int depth)
        {
            if (depth <= 0)
            {
                M10Trace.Mark(8);
                return total;
            }
            total += depth;
            M10Trace.Mark(2);
            return OddStep(depth - 1);
        }
        int OddStep(int depth)
        {
            if (depth <= 0)
            {
                M10Trace.Mark(7);
                return total + 1;
            }
            total += depth;
            M10Trace.Mark(1);
            return EvenStep(depth - 1);
        }
        var result = EvenStep(count);
        return result * 1000000 + M10Trace.Value;
    }

    public static int M10LoopRecursiveCapture(int count)
    {
        M10Trace.Reset();
        int total = 0;
        for (int index = 1; index <= count; index++)
        {
            int item = index * 2;
            int AddDown(int depth)
            {
                if (depth <= 0) return item;
                M10Trace.Mark(depth % 10);
                return AddDown(depth - 1) + item;
            }
            total += AddDown(index);
        }
        return total * 1000000 + M10Trace.Value;
    }

    public static async Task<int> M10AsyncBranches(int mode)
    {
        M10Trace.Reset();
        int total = 0;
        try
        {
            M10Trace.Mark(1);
            await Task.Yield();
            if (mode == 0)
            {
                M10Trace.Mark(2);
                total = 10;
            }
            else
            {
                for (int index = 0; index < mode; index++)
                {
                    M10Trace.Mark(3);
                    await Task.Yield();
                    total += index + 1;
                }
            }
            M10Trace.Mark(4);
            await Task.Yield();
            M10Trace.Mark(5);
        }
        finally
        {
            M10Trace.Mark(6);
        }
        return total * 1000000 + M10Trace.Value;
    }

    public static async Task<int> M10AsyncFinally(int mode)
    {
        M10Trace.Reset();
        int total = 0;
        try
        {
            M10Trace.Mark(1);
            await Task.Yield();
            if (mode == 0)
            {
                M10Trace.Mark(2);
                total = 7;
            }
            else if (mode == 3)
            {
                M10Trace.Mark(7);
                throw new ArgumentException("unhandled");
            }
            else if (mode == 1)
            {
                M10Trace.Mark(3);
                throw new InvalidOperationException("async");
            }
            else
            {
                for (int index = 0; index < 2; index++)
                {
                    M10Trace.Mark(4);
                    await Task.Yield();
                    total += index + 1;
                }
            }
        }
        catch (InvalidOperationException)
        {
            M10Trace.Mark(5);
            total = 9;
        }
        finally
        {
            await Task.Yield();
            M10Trace.Mark(6);
        }
        return total * 1000000 + M10Trace.Value;
    }
}
