using SharpJs.Web;

internal class Accumulator
{
    private int value;
    public string? Label;
    public int Initial;

    public Accumulator(int initial)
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

internal sealed class DoubleAccumulator(int initial) : Accumulator(initial)
{
    public override int Adjust(int amount) => Add(amount * 2);
}

internal struct Counter
{
    public int Value;
    public void Increase(int amount) => Value += amount;
}

[ESModule("readable-structures.js")]
public static class ReadableStructures
{
    private static int calls;

    private static bool Probe(int value)
    {
        calls++;
        return value > 0;
    }

    public static int Conditional(int value)
    {
        if (value < 0)
            return -value;
        return value * 2;
    }

    public static int ShortCircuit(int value)
    {
        calls = 0;
        var result = Probe(value) && Probe(value - 1);
        return calls * 10 + (result ? 1 : 0);
    }

    public static bool Either(int value)
    {
        calls = 0;
        return Probe(value) || Probe(-value);
    }

    private static string? ReadText(string? text, int mark)
    {
        Record(mark);
        return text;
    }

    public static string DefaultText(string? text) => text ?? "default";

    public static string ChooseText(string? text)
    {
        calls = 0;
        return ReadText(text, 1) ?? ReadText("fallback", 2)!;
    }

    public static string UseText(string? text)
    {
        calls = 0;
        return ReadText(text ?? ReadText("fallback", 2), 3)!;
    }

    private static int GetScore(int input) => Record(input + 1);

    public static int Twice(int score)
    {
        calls = 0;
        var saved = GetScore(score);
        Record(2);
        return saved + saved;
    }

    public static int TwoRanges(int limit)
    {
        calls = 0;
        for (int i = 0; i < limit; i++) Record(i);
        for (int j = limit; j > 0; j--) Record(j);
        return calls;
    }

    public static bool NegatedComparison(int dividend, int divisor)
        => !((double)dividend / divisor > 0);

    public static bool ConditionalProbe(bool first, int value)
    {
        calls = 0;
        return first ? Probe(value) : Probe(-value) && Probe(value + 5);
    }

    public static int CopyAndMutate(int initial, int amount)
    {
        var original = new Counter { Value = initial };
        var copy = original;
        copy.Increase(amount);
        return original.Value * 100 + copy.Value;
    }

    public static int EscapingCounter(int limit)
    {
        int index;
        for (index = 0; index < limit; index++) Record(index);
        return index;
    }

    public static int WrapCounter(int limit)
    {
        int index;
        for (index = int.MaxValue; index == limit; index++) Record(1);
        return index;
    }

    public static int NestedScope(int limit)
    {
        calls = 0;
        var sum = 0;
        for (var index = 3; index > limit; index--)
        {
            if (index == 2) continue;
            var saved = Record(index);
            Record(4);
            sum += saved + saved;
        }
        return sum;
    }

    public static int Guard(int value)
    {
        calls = 0;
        if (value != 0 && Probe(12 / value)) calls += 10;
        return calls;
    }

    public static int ForLoop(int limit)
    {
        var sum = 0;
        for (var index = 0; index < limit; index++)
            sum += index;
        return sum;
    }

    public static int WhileLoop(int value)
    {
        var count = 0;
        while (value > 0)
        {
            value--;
            count++;
        }
        return count;
    }

    public static int DoWhileLoop(int value)
    {
        var count = 0;
        do
        {
            value--;
            count++;
        } while (value > 0);
        return count;
    }

    public static int SumArray(int first, int second)
    {
        var sum = 0;
        foreach (var item in new[] { first, second }) sum += item;
        return sum;
    }

    private static int Record(int value)
    {
        calls = calls * 10 + value;
        return value;
    }

    public static int Order()
    {
        calls = 0;
        var result = new Accumulator(Record(1)).Add(Record(2));
        return calls * 10 + result;
    }

    private static int Change(ref int value) => ++value;
    public static int Alias(int value) => value * 10 + Change(ref value);

    public static int NullReceiver()
    {
        calls = 0;
        Accumulator receiver = null!;
        try { return receiver!.Add(Record(3)); }
        catch (System.NullReferenceException) { return calls; }
    }

    public static int CleanupCount() => calls;

    private static Accumulator? Pick(Accumulator? receiver)
    {
        Record(1);
        return receiver;
    }

    private static int InitialOrDefault(Accumulator? receiver) =>
        receiver == null ? Record(2) : receiver.Initial;

    public static int OptionalField(bool present, int initial)
    {
        calls = 0;
        return InitialOrDefault(Pick(present ? new Accumulator(initial) : null));
    }

    public static int OptionalCall(bool present, int amount)
    {
        calls = 0;
        var receiver = present ? new Accumulator(4) : null;
        Pick(receiver)?.Adjust(3);
        return receiver?.Adjust(amount) ?? Record(2);
    }

    private static int AdjustOrDefault(Accumulator? receiver) => receiver?.Adjust(5) ?? -1;

    public static int Dispatch(bool derived) =>
        AdjustOrDefault(derived ? new DoubleAccumulator(3) : new Accumulator(3));

    private static int AddOrDefault(Accumulator? receiver) => receiver?.Add(5) ?? -1;

    public static int Direct(bool present) =>
        AddOrDefault(present ? new DoubleAccumulator(3) : null);

    private static string? ReadLabel(Accumulator? receiver) =>
        receiver is null ? ReadText("missing", 2) : receiver.Label;

    public static string? OptionalLabel(bool present, string? text)
    {
        calls = 0;
        return ReadLabel(Pick(present ? new Accumulator(0) { Label = text } : null));
    }

    private static void Observe(int value) => Record(value + 1);

    private static void Notify(System.Action<int>? callback, int divisor) =>
        callback?.Invoke(Record(12 / divisor));

    public static int OptionalDelegate(bool present, int divisor)
    {
        calls = 0;
        Notify(present ? new System.Action<int>(Observe) : null, divisor);
        return calls;
    }

    public static int Protected(int value)
    {
        calls = 0;
        try { return 42 / value; }
        catch (System.DivideByZeroException) { return -1; }
        finally { calls++; }
    }

    public static int ProtectedLoops(int count, int divisor)
    {
        calls = 0;
        try
        {
            for (var i = 0; i < count; i++) Record(1);
            for (var j = count; j > 0; j--) Record(6 / divisor);
        }
        catch (System.DivideByZeroException) { Record(8); }
        finally { Record(9); }
        return calls;
    }

    public static int DoWhileProbe(int value)
    {
        calls = 0;
        int saved;
        do
        {
            saved = Record(value--);
            Record(7);
        } while (saved > 1);
        return calls;
    }

    public static int Select(int value) => value switch
    {
        0 => 13,
        1 => 17,
        2 => 19,
        3 => 29,
        _ => 23
    };

    public static int Shifted(int value) => value switch
    {
        -12 => 7,
        -11 => 11,
        -9 => 13,
        -8 => 17,
        _ => 19
    };

    public static int Sparse(int value)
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

    public static int CheckedSelector(int value) => checked(value - 1) switch
    {
        0 => 101,
        1 => 102,
        2 => 103,
        3 => 104,
        _ => 105
    };

    public static int SeparateTests(int value)
    {
        calls = 0;
        if (value == -5) return 1;
        Record(7);
        if (value == 0) return 2;
        Record(8);
        if (value == 20) return 3;
        return 4;
    }

    public static void GuardedVoid(int value)
    {
        calls = 0;
        if (value == 0) return;
        Record(1);
        if (value < 0) return;
        Record(2);
    }

    public static void StopInsideLoop(int value)
    {
        calls = 0;
        for (var i = 0; i < value; i++)
        {
            if (i == 2) return;
            Record(i + 1);
        }
        Record(9);
    }

    public static int SelectEffect(int value)
    {
        calls = 0;
        int result;
        switch (value)
        {
            case 0:
            case 2:
                var saved = Record(1);
                Record(2);
                result = saved + calls;
                break;
            case 1:
                result = Record(3);
                break;
            case 3:
                result = Record(4);
                break;
            case 4:
                result = Record(5);
                break;
            default:
                result = Record(6);
                break;
        }
        return result;
    }

    public static int ConstructAndCall(int initial, int amount) =>
        new Accumulator(initial).Add(amount);

    private static string? savedText;

    public static string? CacheText(string? text, bool clear)
    {
        calls = 0;
        if (clear) savedText = null;
        return savedText ??= ReadText(text, 1);
    }

    public static int CachedMethod(int value)
    {
        calls = 0;
        System.Func<int, int> callback = Record;
        callback(value);
        callback(value + 1);
        return calls;
    }

    public static int VirtualDelegate(bool present, int amount)
    {
        calls = 0;
        Accumulator? target = present ? new DoubleAccumulator(3) : null;
        System.Func<int, int> callback = target!.Adjust;
        return callback(Record(amount));
    }

    public static int InitializeObject(int value)
    {
        calls = 0;
        var item = new Accumulator(Record(1)) { Initial = value, Label = "abc" };
        return item.Initial + item.Add(Record(2));
    }

    private static int UpdateParameter(Counter copy, int amount)
    {
        Change(ref copy.Value);
        copy.Increase(amount);
        return copy.Value;
    }

    public static int ParameterCopy(int value, int amount)
    {
        var original = new Counter { Value = value };
        return UpdateParameter(original, amount) * 100 + original.Value;
    }

    public static int NestedReturn(int value)
    {
        calls = 0;
        return value < 0 ? Record(1) : value == 0 ? Record(2) : Record(3);
    }

    public static int LoopExits(int count)
    {
        calls = 0;
        while (count > 0)
        {
            count--;
            if (count == 3) continue;
            Record(count);
            if (count == 1) break;
            Record(9);
        }
        return calls;
    }

    public static int IndexedArray(int first, int second)
    {
        var sum = 0;
        var array = new[] { first, second };
        for (int i = 0; i < array.Length; i++) sum += array[i] * i;
        return sum;
    }

    public static int Bits(int value, int count)
    {
        value ^= 5;
        value <<= count;
        value >>= count & 7;
        return (byte)value;
    }

    public static long ShiftWide(long value, int count) => value << count;
    public static float SingleAdd(float left, float right) => left + right;

    public static int StringKey(string? value)
    {
        if (value == "cat") return 1;
        if (value == "dog") return 2;
        if (value == "😀") return 3;
        if (value == "bat") return 1;
        return -1;
    }

    public static int StringPartition(string? value) => value switch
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

    public static string Joined(string? value) => string.Concat(string.Concat("a", "b"), value);

    public static int Chain(int left, int right)
    {
        calls = 0;
        left = right = Record(left + right);
        return left + right + calls;
    }

    public static int LocalScale(int value)
    {
        static int Scale(int n) => n * 3;
        return Scale(value) + Scale(value + 1);
    }

    public static int CapturedOffset(int value)
    {
        int AddOffset(int n) => n + value;
        return AddOffset(3) + AddOffset(4);
    }

    private static System.Action<int>? current;

    private static void Replace(int value)
    {
        Record(value);
        current = Observe;
    }

    public static int CachedSnapshot(int value)
    {
        calls = 0;
        current = null;
        var callback = current ??= Replace;
        callback(value);
        callback(value + 1);
        current!(value + 2);
        return calls;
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

    public static int SharedCapture(int value)
    {
        System.Func<int> next = () => ++value;
        System.Func<int> read = () => value;
        return next() * 100 + read() * 10 + next();
    }

    public static int NestedCopy(int value)
    {
        var pair = new CounterPair { First = new Counter { Value = value } };
        var copy = pair;
        Change(ref copy.First.Value);
        return pair.First.Value * 10 + copy.First.Value;
    }

    public static int SwitchInLoop(int count)
    {
        var sum = 0;
        while (count > 0)
        {
            count--;
            switch (count)
            {
                case 0: return sum + 10;
                case 1: continue;
                case 2: sum += 2; break;
                case 3: goto Done;
                case 4: sum += 4; continue;
                default: sum += 5; break;
            }
            sum += 7;
        }
    Done:
        return sum;
    }

    public static int TestAndStep(int n)
    {
        int sum = 0;
        while (n > 0)
        {
            n--;
            if (n == 4) continue;
            if (n == 2) goto Step;
            sum += n;
        Step:
            sum++;
        }
        return sum;
    }

    public static int SumUnsigned(uint left, uint right)
    {
        int sum = 0;
        foreach (var item in new[] { left, right }) sum += (int)item;
        return sum;
    }

    public static long SumWide(ulong left, ulong right)
    {
        long sum = 0;
        foreach (var item in new[] { left, right }) sum += (long)item;
        return sum;
    }

    public static float SumSingles(float left, float right)
    {
        float sum = 0;
        foreach (var item in new[] { left, right }) sum += item;
        return sum;
    }

    public static int SumEmpty()
    {
        int sum = 0;
        foreach (var item in new int[0]) sum += item;
        return sum;
    }

    public static int Reassign(int input)
    {
        int result = input;
        ref int address = ref result;
        address = input + 1;
        return result;
    }

    public static int MappedFailure(int divisor)
    {
        var quotient = 120 / divisor;
        return quotient + 1;
    }
    public static int MutableOffset(int value)
    {
        int Increase(int amount) => value += amount;
        return Increase(1) * 10 + Increase(2);
    }

    private static int Increment(int value) => value + 1;
    private static int Relay(int value) => Increment(value);
    private static int BoundRelay(int value) => Increment(value);

    public static int ForwardValue(int value)
    {
        calls = 0;
        return Relay(Record(value)) * 10 + calls;
    }

    public static int ForwardIdentity(int value)
    {
        System.Func<int, int> callback = BoundRelay;
        return callback(value) + BoundRelay(value);
    }

    private static int MatchType(Accumulator? item)
    {
        if (item is DoubleAccumulator)
            return ((DoubleAccumulator)item).Initial;
        return -1;
    }

    public static int CheckType(int kind) =>
        MatchType(kind == 0 ? null : kind == 1 ? new Accumulator(2) : new DoubleAccumulator(3));

    public static int ProtectedSwitch(int key)
    {
        calls = 0;
        try
        {
            int selected = key switch
            {
                -3 => 1,
                -2 => 2,
                -1 => 3,
                0 => 4,
                1 => 5,
                _ => 6
            };
            Record(selected);
        }
        finally
        {
            Record(7);
        }
        return calls;
    }

    public static int OrderedSetters(int second)
    {
        calls = 0;
        var item = new Assignments { First = Record(1), Second = Record(8 / second) };
        return item.Read() * 10000 + calls;
    }

    private sealed class Assignments
    {
        private int result;
        public int First { set { Record(2); result = value; } }
        public int Second { set { Record(3); result = result * 10 + value; } }
        public int Read() => result;
    }

    public static int SwapValues(int left, int right)
    {
        calls = 0;
        (left, right) = (Record(right), Record(left));
        return (left * 10 + right) * 100 + calls;
    }

    public static int CompetingFailure(bool present, int divisor)
    {
        calls = 0;
        Accumulator? target = present ? new Accumulator(1) : null;
        return target!.Add(Record(2) / divisor);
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

    public static int ResetAliased(int amount)
    {
        Counter counter = new() { Value = 17 };
        ref Counter alias = ref counter;
        counter = default;
        alias.Increase(amount);
        return counter.Value;
    }

    private static int MutateSharedCounter(ref Counter first, ref Counter second, int left, int right)
    {
        first.Increase(left);
        var snapshot = first.Value;
        second.Increase(right);
        return snapshot * 100 + first.Value;
    }

    public static int SharedCounterAliases(int initial, int left, int right)
    {
        var counter = new Counter { Value = initial };
        var observed = MutateSharedCounter(ref counter, ref counter, left, right);
        return observed * 100 + counter.Value;
    }

    private static int ReplaceSharedAccumulator(
        ref Accumulator first, ref Accumulator second, int added, int replacement)
    {
        var before = first.Add(added);
        second = new Accumulator(replacement);
        return before * 1000 + first.Initial * 100 + second.Initial;
    }

    public static int SharedReferenceAliases(int initial, int added, int replacement)
    {
        var item = new Accumulator(initial);
        var observed = ReplaceSharedAccumulator(ref item, ref item, added, replacement);
        return observed * 100 + item.Initial;
    }

    public static int ShortCircuitReceiver(bool skip, bool present, int divisor)
    {
        calls = 0;
        Accumulator? receiver = present ? new Accumulator(1) : null;
        if (skip || receiver!.Add(Record(2) / divisor) > 0)
            return calls * 10 + 1;
        return calls * 10;
    }

    public static int WideSelection(long key)
    {
        calls = 0;
        int result = Record(1) + (key switch
        {
            long.MinValue => Record(2),
            -9007199254740993L => Record(3),
            0 => Record(4),
            9007199254740993L => Record(5),
            long.MaxValue => Record(6),
            _ => Record(7)
        });
        return result * 100 + calls;
    }

    public static int RangeSelection(int key)
    {
        calls = 0;
        var result = Record(1) + (key switch
        {
            < -1_000_000 => Record(2),
            <= -20 => Record(3),
            >= 20 and <= 1_000_000 => Record(4),
            > 1_000_000 => Record(5),
            _ => Record(6)
        });
        return result * 100 + calls;
    }

    public static int StepAndExit(int limit, int stop)
    {
        calls = 0;
        int sum = 0;
        for (int i = 0; i < limit; i += (i & 1) == 0 ? Record(1) : Record(2))
        {
            try
            {
                if (i == stop) goto Done;
                if (i == 0) continue;
                sum += i;
            }
            finally
            {
                Record(3);
            }
        }
    Done:
        return sum * 100000 + calls;
    }

    public static int SwitchWithStep(int limit)
    {
        calls = 0;
        int sum = 0;
        for (int i = 0; i < limit; i++)
        {
            switch (i)
            {
                case 0: continue;
                case 1: sum += 3; break;
                case 2: sum += 5; continue;
                case 3: break;
                case 4: return sum;
                default: sum++; break;
            }
            sum += Record(i);
        }
        return sum;
    }
}

internal struct CounterPair
{
    public Counter First;
}
