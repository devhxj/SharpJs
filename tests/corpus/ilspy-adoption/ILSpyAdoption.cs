using System.Collections.Generic;
using System.Threading.Tasks;
using SharpJs.Web;

internal class AdoptAccumulator
{
    private int value;
    public string? Label = null;
    public int Initial;

    public AdoptAccumulator(int initial)
    {
        value = initial;
        Initial = initial;
    }

    public int Add(int amount)
    {
        value += amount;
        return value;
    }

    public virtual int Adjust(int amount) => Add(amount);
}

internal sealed class AdoptDerived(int initial) : AdoptAccumulator(initial)
{
    public override int Adjust(int amount) => Add(amount * 2);
}

internal struct AdoptCounter
{
    public int Value;
    public void Increase(int amount) => Value += amount;
}

internal struct AdoptPair
{
    public AdoptCounter First;
}

internal sealed class AdoptAssignments
{
    private int result;
    private static int trace;

    public static int ResetTrace() => trace = 0;
    public static int Trace => trace;
    private static int Record(int value)
    {
        trace = trace * 10 + value;
        return value;
    }

    public int First { set { Record(2); result = value; } }
    public int Second { set { Record(3); result = result * 10 + value; } }
    public int Read() => result;

    public static int OrderedSetters(int second)
    {
        trace = 0;
        var item = new AdoptAssignments { First = Record(1), Second = Record(8 / second) };
        return item.Read() * 10000 + trace;
    }
}

internal sealed class AdoptIndexed
{
    private readonly int[] items = new int[3];
    private static int trace;

    public static int ResetTrace() => trace = 0;
    public static int Trace => trace;
    private static int Index(int value)
    {
        trace = trace * 10 + value;
        return value;
    }

    public int this[int index]
    {
        get => items[index];
        set
        {
            trace = trace * 10 + 9;
            items[index] = value;
        }
    }

    public static int SideEffectingIndex(int value, int index)
    {
        trace = 0;
        var target = new AdoptIndexed();
        target[Index(index)] += value;
        return target[0] * 1000 + target[1] * 100 + trace;
    }
}

internal sealed class AdoptNode
{
    public string? Text;
    public AdoptNode? Next;

    public AdoptNode(string? text, AdoptNode? next = null)
    {
        Text = text;
        Next = next;
    }

    public int Measure(int mark)
    {
        AdoptTrace.Mark(mark);
        return Text?.Length ?? -1;
    }
}

internal static class AdoptTrace
{
    private static int value;
    public static int Reset() => value = 0;
    public static int Mark(int mark) => value = value * 10 + mark;
    public static int Value => value;
}

internal sealed class AdoptCursor
{
    private int current;
    public int Current { get { AdoptTrace.Mark(2); return current; } }
    public bool MoveNext() { AdoptTrace.Mark(1); return ++current <= 2; }
}

internal sealed class AdoptDisposable : IDisposable
{
    private readonly int mark;
    public AdoptDisposable(int mark) => this.mark = mark;
    public void Dispose() => AdoptTrace.Mark(mark);
}

[ESModule("ilspy-adoption.js")]
public static partial class ILSpyAdoption
{
    private static int calls;
    private static int Record(int value)
    {
        calls = calls * 10 + value;
        return value;
    }

    private static bool Probe(int value)
    {
        calls++;
        return value > 0;
    }

    public static int TraceCount() => calls;

    public static int SwitchInLoop(int count)
    {
        calls = 0;
        var sum = 0;
        while (count > 0)
        {
            count--;
            switch (count)
            {
                case 0:
                    Record(9);
                    return sum + 10;
                case 1:
                    Record(1);
                    continue;
                case 2:
                    sum += 2;
                    Record(2);
                    break;
                case 3:
                    goto Done;
                case 4:
                    sum += 4;
                    continue;
                default:
                    sum += 5;
                    break;
            }
            sum += Record(7);
        }
    Done:
        return sum * 100 + calls;
    }

    public static int NestedContinueSwitch(int limit)
    {
        calls = 0;
        var sum = 0;
        for (var i = 0; i < limit; i++)
        {
            switch (i)
            {
                case 0:
                    continue;
                case 1:
                    sum += 3;
                    break;
                case 2:
                    sum += 5;
                    continue;
                case 3:
                    break;
                case 4:
                    return sum + Record(4);
                default:
                    sum++;
                    break;
            }
            sum += Record(i);
        }
        return sum * 100 + calls;
    }

    public static int NestedConditional(bool first, int value)
    {
        calls = 0;
        var result = first ? Probe(value) : Probe(-value) && Probe(value + 5);
        return calls * 10 + (result ? 1 : 0);
    }

    public static int ConditionalRightThrow(bool first, int divisor)
    {
        calls = 0;
        try
        {
            return first ? Record(1) : Record(12 / divisor);
        }
        catch (System.DivideByZeroException)
        {
            return calls * 100 + 7;
        }
    }

    public static int SparseIntegerSwitch(int value)
    {
        calls = 0;
        return Record(value) switch
        {
            int.MinValue => Record(1),
            -100 => Record(2),
            0 => Record(3),
            9 or 50000 => Record(4),
            int.MaxValue => Record(5),
            _ => Record(6)
        };
    }

    public static int ShiftedIntegerSwitch(int value) => value switch
    {
        -12 => 7,
        -11 => 11,
        -9 => 13,
        -8 => 17,
        _ => 19
    };

    public static int StringSwitch(string? value)
    {
        calls = 0;
        var result = value switch
        {
            null => 10,
            "" => 11,
            "x" => 12,
            "ab" => 13,
            "cd" => 14,
            "😀" => 15,
            "test" or "case" => 16,
            "testing" => 17,
            "switch" => 18,
            "partition" => 19,
            _ => 20
        };
        return result * 100 + calls;
    }

    public static int HashBucket(string? value)
    {
        calls = 0;
        if (value is null || Record(value.Length & 3) != 3) return -1;
        if (value == "one") return 1;
        if (value == "two") return 2;
        if (value == "six") return 6;
        return -2;
    }

    private static int Change(ref int value) => ++value;

    public static int Alias(int value) => value * 10 + Change(ref value);

    public static int ResetAliased(int amount)
    {
        AdoptCounter counter = new() { Value = 17 };
        ref AdoptCounter alias = ref counter;
        counter = default;
        alias.Increase(amount);
        return counter.Value;
    }

    public static int CompetingFailure(bool present, int divisor)
    {
        calls = 0;
        AdoptAccumulator? target = present ? new AdoptAccumulator(1) : null;
        return target!.Add(Record(2) / divisor);
    }

    public static int Bits(int value, int count)
    {
        value ^= 5;
        value <<= count;
        value >>= count & 7;
        return (byte)value;
    }

    public static long ShiftWide(long value, int count) => value << count;

    public static int WrapCounter(int limit)
    {
        int index;
        for (index = int.MaxValue; index == limit; index++) Record(1);
        return index;
    }

    public static int SwapValues(int left, int right)
    {
        calls = 0;
        (left, right) = (Record(right), Record(left));
        return (left * 10 + right) * 100 + calls;
    }

    public static int NestedCopy(int value)
    {
        var pair = new AdoptPair { First = new AdoptCounter { Value = value } };
        var copy = pair;
        Change(ref copy.First.Value);
        return pair.First.Value * 10 + copy.First.Value;
    }

    public static int OrderedSetters(int second) => AdoptAssignments.OrderedSetters(second);

    public static int SideEffectingIndex(int value, int index) => AdoptIndexed.SideEffectingIndex(value, index);

    public static bool UnorderedCompare(double value) => !(value < 0);

    private static int PickInt(AdoptAccumulator? receiver)
    {
        Record(1);
        return receiver?.Initial ?? -1;
    }

    public static int OptionalField(bool present, int initial)
    {
        calls = 0;
        return PickInt(present ? new AdoptAccumulator(initial) : null);
    }

    private static string? ReadLabel(AdoptNode? node)
    {
        Record(2);
        return node?.Text;
    }

    public static string? OptionalChain(bool root, string? middle, string? end)
    {
        calls = 0;
        var node = root ? new AdoptNode(middle, middle == null ? null : new AdoptNode(end)) : null;
        var label = ReadLabel(node);
        var next = node?.Next;
        var endText = next?.Text ?? "next-null";
        return string.Concat(string.Concat(label ?? "root-null", ":", endText), calls == 2 ? ":once" : ":other");
    }

    public static int OptionalArgument(bool present, int divisor)
    {
        calls = 0;
        AdoptNode? node = present ? new AdoptNode("x") : null;
        return node?.Measure(Record(12 / divisor)) ?? -1;
    }

    public static int ExceptionFilterTrace(int mode)
    {
        AdoptTrace.Reset();
        try
        {
            try
            {
                AdoptTrace.Mark(1);
                if (mode != 0) throw new System.InvalidOperationException("filter");
                AdoptTrace.Mark(2);
            }
            catch (System.InvalidOperationException) when (AdoptTrace.Mark(3) > 0 && 2 / (3 - mode) == 1 && mode == 1)
            {
                AdoptTrace.Mark(4);
            }
            finally
            {
                AdoptTrace.Mark(5);
            }
        }
        catch (System.InvalidOperationException)
        {
            AdoptTrace.Mark(6);
        }
        return AdoptTrace.Value;
    }

    public static int ThrowInFinally(int mode)
    {
        AdoptTrace.Reset();
        try
        {
            AdoptTrace.Mark(1);
            if (mode == 1) throw new System.ArgumentException("body");
            AdoptTrace.Mark(2);
        }
        finally
        {
            AdoptTrace.Mark(3);
            if (mode != 0) throw new System.InvalidOperationException("cleanup");
        }
        return AdoptTrace.Value;
    }

    public static int ContinueInCatchInForeach(int count)
    {
        AdoptTrace.Reset();
        for (var value = 0; value < count; value++)
        {
            try
            {
                if (value == 1) throw new System.ArgumentException("negative");
                AdoptTrace.Mark(value);
            }
            catch (System.ArgumentException)
            {
                AdoptTrace.Mark(9);
                continue;
            }
            AdoptTrace.Mark(8);
        }
        return AdoptTrace.Value;
    }

    public static int Captures(int value)
    {
        int Increment(int amount) => value += amount;
        int Read() => value;
        return Increment(1) * 100 + Read() * 10 + Increment(2);
    }

    public static int IterationCaptures(int count)
    {
        calls = 0;
        System.Action? deferred = null;
        for (var i = 0; i < count; i++)
        {
            int item = i + 1;
            deferred += () => Record(item);
        }
        deferred?.Invoke();
        return calls;
    }

    private static int IncrementValue(int value) => value + 1;
    private static int Relay(int value) => IncrementValue(value);

    public static int DelegateCalls(int initial, int amount)
    {
        calls = 0;
        var target = new AdoptAccumulator(initial);
        System.Func<int, int> callback = target.Add;
        var constructed = new AdoptAccumulator(Record(1)).Add(Record(2));
        var forwarded = Relay(Record(3));
        return callback(amount) * 10000 + constructed * 100 + forwarded * 10 + calls;
    }

    public static int VirtualDelegate(bool derived, int amount)
    {
        AdoptAccumulator target = derived ? new AdoptDerived(3) : new AdoptAccumulator(3);
        System.Func<int, int> callback = target.Adjust;
        return callback(amount);
    }

    public static int Multicast(int value)
    {
        calls = 0;
        System.Action<int>? handler = null;
        static void Mark(int x) => Record(x);
        handler += Mark;
        handler += x => Record(x + 1);
        handler(value);
        handler -= Mark;
        handler!(value);
        return calls;
    }

    public static int ForeachArray(int count)
    {
        calls = 0;
        var sum = 0;
        var values = new int[count];
        for (var i = 0; i < count; i++) values[i] = i == 1 ? -1 : i == 3 ? 99 : i;
        foreach (var value in values)
        {
            if (value < 0) continue;
            if (value == 99) break;
            sum += Record(value);
        }
        return sum * 100 + calls;
    }

    public static async Task<int> AsyncStack(int value)
    {
        calls = 0;
        try
        {
            var a = Record(value);
            await Task.Yield();
            var b = Record(a + 1);
            await Task.Yield();
            return b + 10;
        }
        catch (System.Exception)
        {
            return calls * 100 + 9;
        }
        finally
        {
            Record(7);
        }
    }

    public static bool Empty(int count) => new int[count].Length == 0;

    public static bool NegativeIndex(string value, int index) => value[index] == 'b';

    private static int Mutate(in AdoptCounter input)
    {
        input.Increase(7);
        return input.Value;
    }

    public static int ReadOnly(int value)
    {
        var input = new AdoptCounter { Value = value };
        return Mutate(in input) * 10 + input.Value;
    }

    public static int AddressOrder(int mode)
    {
        AdoptTrace.Reset();
        AdoptAccumulator? receiver = mode == 0 ? null : new AdoptAccumulator(4);
        try
        {
            Write(ref receiver!.Initial, AdoptTrace.Mark(1) / (mode - 1), mode);
        }
        catch (NullReferenceException) { return AdoptTrace.Mark(5); }
        catch (DivideByZeroException) { return AdoptTrace.Mark(6); }
        catch (ArgumentException) { return AdoptTrace.Mark(7); }
        return AdoptTrace.Mark(receiver.Initial);

        static void Write(ref int destination, int amount, int mode)
        {
            AdoptTrace.Mark(2);
            if (mode == 2) throw new ArgumentException("callee");
            destination += amount + 1;
        }
    }

    public static int DisposeEarly(bool early)
    {
        AdoptTrace.Reset();
        var resource = new AdoptDisposable(3);
        try
        {
            if (early) return AdoptTrace.Mark(1);
            throw new ArgumentException("body");
        }
        finally
        {
            if (resource != null) resource.Dispose();
        }
    }

    public static int ResourceTrace() => AdoptTrace.Value;

    public static int ChangingResource()
    {
        AdoptTrace.Reset();
        var current = new AdoptDisposable(1);
        var saved = current;
        try { current = new AdoptDisposable(2); }
        finally { saved.Dispose(); }
        current.Dispose();
        return AdoptTrace.Value;
    }

    public static int ReadCursor(bool early)
    {
        AdoptTrace.Reset();
        var cursor = new AdoptCursor();
        var result = 0;
        while (cursor.MoveNext())
        {
            result += cursor.Current + cursor.Current;
            if (early) return AdoptTrace.Value * 10 + result;
        }
        return AdoptTrace.Value * 10 + result;
    }

    public static int TwoFields(int x, int y)
    {
        int Sum(int scale) => x * scale + y;
        return Sum(3);
    }

    public static int Recursive(int count, int seed)
    {
        int Even(int n) => n <= 0 ? seed : Odd(n - 1);
        int Odd(int n) => n <= 0 ? -seed : Even(n - 1);
        return Even(count);
    }

    public static int Shadow(int count)
    {
        Func<int> first, second;
        { int item = count + 1; first = () => item; }
        { int item = count + 2; second = () => item; }
        return first() * 10 + second();
    }

    public static async Task<int> NativePause(int value)
    {
        await Task.Yield();
        return value + 1;
    }

    public static async Task<int> RepeatAwait(int count, bool fail)
    {
        calls = 0;
        try
        {
            for (int i = 0; i < count; i++)
            {
                await Task.Yield();
                Record(i + 1);
            }
            return calls;
        }
        finally
        {
            Record(9);
            if (fail) throw new InvalidOperationException("cleanup");
        }
    }

    public static int SourceScopes(int value)
    {
        calls = 0;
        var sum = 0;
        for (var i = 0; i < value; i++)
        {
            if (i == 2) continue;
            var saved = Record(i);
            sum += saved + saved;
        }
        return sum * 100 + calls;
    }

    public static int MappedLoop(int check, int step)
    {
        var sum = 0;
        for (var i = 0;
             i < 12 / check;
             i += 6 / step)
        {
            sum += i;
            if (i >= 12 || step < 0 || step > 6) break;
        }
        return sum;
    }

    private static int ReadOrThrow(ref int value, int mode)
    {
        if (mode == 0 || mode == 5) return 7;
        if (mode == 2) value = 4;
        throw new ArgumentException("read");
    }

    private static bool Observe(int mode, int value)
    {
        AdoptTrace.Mark(value);
        if (mode == 4) throw new InvalidOperationException("filter");
        return mode == 1 || mode == 2;
    }

    public static int SearchAndUnwind(int mode)
    {
        AdoptTrace.Reset();
        int value = 1;
        try
        {
            value = ReadOrThrow(ref value, mode);
            return value;
        }
        catch (ArgumentException) when (Observe(mode, value))
        {
            return value + 10;
        }
        finally
        {
            AdoptTrace.Mark(value);
            value = 9;
            AdoptTrace.Mark(value);
            if (mode >= 5) throw new InvalidOperationException("cleanup");
        }
    }

    private static AdoptCounter CopyOut(ref AdoptCounter value)
    {
        try { return value; }
        finally { value.Value = 9; }
    }

    private static ref int AddressOut(ref AdoptCounter value)
    {
        try { return ref value.Value; }
        finally { value.Value = 9; }
    }

    public static int StoredResult(bool address)
    {
        var counter = new AdoptCounter { Value = 3 };
        if (!address) return CopyOut(ref counter).Value * 10 + counter.Value;
        ref var alias = ref AddressOut(ref counter);
        int saved = alias;
        alias = 6;
        return saved * 10 + counter.Value;
    }

    public static string? ChainedRead(int form, int state)
    {
        AdoptNode? root = state == 0 ? null : new AdoptNode("root",
            state == 1 ? null : new AdoptNode(state == 2 ? null : "text"));
        if (form == 0) return root?.Next!.Text;
        if (form == 1) return root?.Next?.Text;
        return (root?.Next)!.Text;
    }
}
