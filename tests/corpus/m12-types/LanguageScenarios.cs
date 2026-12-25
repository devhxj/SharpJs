using System.Numerics;

public static partial class TypeScenarios
{
    private enum Wide : long { First = 0, Last = 1L << 40 }

    private static Wide Echo(Wide value) => value;

    public static long EnumBits(bool high)
    {
        object boxed = high ? Wide.Last : Wide.First;
        return (long)Echo((Wide)boxed) + 5;
    }

    public static int TupleDefault(int x)
    {
        (int A, long B, string? C) value = default;
        value.A = x;
        return value.A + (int)value.B + (value.C is null ? 10 : -1);
    }

    public static int TupleMembers(int x)
    {
        var a = ValueTuple.Create(x, "a");
        var b = (x + 1, "a");
        var other = (x, "a");
        int hash = EqualityComparer<int>.Default.GetHashCode(x);
        return (a.Equals(b) ? 1 : 0) + (other.Equals(a) ? 10 : 0)
            + (a.GetHashCode() == other.GetHashCode() ? 100 : 0) + a.ToString().Length + hash;
    }

    public static int LongTuple(int x)
    {
        var all = (1, 2, 3, 4, 5, 6, 7, x, 9);
        var copy = all;
        copy.Item8 = 5;
        return all.Item8 * 100 + copy.Item8 * 10 + all.Item9;
    }

    public static string TupleFactory(int x)
    {
        var tuple = ValueTuple.Create(1, 2, 3, 4, 5, 6, 7, x);
        var copy = tuple;
        copy.Item8 += 10;
        return tuple.ToString() + "|" + copy.ToString();
    }

    public static int JaggedIdentity()
    {
        object array = new string[2][][];
        return (array is object[][][] ? 1 : 0) + (array is Array[][] ? 10 : 0) + (array is int[][][] ? 100 : 0);
    }

    public static int TupleAliases(int x)
    {
        var original = (Number: x, Values: new[] { x });
        var copy = original;
        ref int item = ref copy.Number;
        item += 2;
        copy.Values[0] += 3;
        return original.Number * 100 + copy.Number * 10 + original.Values[0];
    }

    private static int IdentityTest<T>(T value) where T : INumber<T> =>
        T.IsZero(value) ? 9 : value < T.One ? 4 : 3;

    public static int GenericIdentities(int value) =>
        IdentityTest(value) * 100 + IdentityTest((uint)value) * 10 + IdentityTest((long)value);

    private static int CompareNumbers<T>(T x, T y) where T : INumber<T> =>
        (x == y ? 1 : 0) + (x != y ? 2 : 0) + (x >= y ? 4 : 0) + (x <= y ? 8 : 0) + (x > y ? 16 : 0);

    private static T Magnitude<T>(T x) where T : INumber<T> => T.Abs(x);
    private static T Increment<T>(T x) where T : INumber<T> => ++x;
    private static T Decrement<T>(T x) where T : INumber<T> => --x;
    private static T Calculate<T>(T x, T y) where T : INumber<T> => (+x - -y) * y / y % y;

    public static int GenericArithmetic(int x) =>
        Calculate(x, 7) + (int)Calculate((uint)x, 7u) + CompareNumbers((ulong)x, 1ul) * 100 +
        Nullable.Compare<ulong>((ulong)x, 1ul) * 1000;

    public static int GenericBounds(int x)
    {
        int flags = Increment(long.MaxValue) < 0 ? 1 : 0;
        if (Decrement(long.MinValue) > 0) flags |= 2;
        if (Increment(byte.MaxValue) == 0) flags |= 4;
        if (Magnitude(uint.MaxValue) == uint.MaxValue) flags |= 8;
        try { return flags * 100 + Magnitude(x); }
        catch (OverflowException) { return -flags; }
    }

    public static int Atomic(int x)
    {
        var value = x;
        var first = Interlocked.Increment(ref value);
        var second = Interlocked.Exchange(ref value, 5);
        var third = Interlocked.CompareExchange(ref value, x, 5);
        return first + second * 10 + third * 100 + Interlocked.Decrement(ref value) * 1000;
    }

    public static int DateTicks(int x)
    {
        var start = new DateTime(2024, 2, 29, 4, 8, 9);
        var next = new DateTime(start.Ticks + x);
        return next.Year + next.Month + next.Day + next.Minute + next.Second +
            (next == start ? 10 : 0) + (next.Equals(start) ? 100 : 0);
    }

    public static int GuidIdentity()
    {
        var a = Guid.Parse("01234567-89ab-CDEF-0123-456789ABCDEF");
        var b = new Guid(a.ToString());
        return (a == b ? 1 : 0) + (a.Equals(b) ? 2 : 0) + (a.Equals(Guid.Empty) ? 4 : 0);
    }

    public static int ParseText(int x)
    {
        var text = System.Text.Json.JsonSerializer.Serialize(x);
        return int.TryParse(text, out int parsed) ? parsed : -5;
    }

    public static string FormatNumbers(int x) => $"[{x}]/{x:D4}/{x:X8}";

    public static string SplitLimited()
    {
        var parts = " , , a, ,b,c".Split(',', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return parts[0] + ":" + parts[1];
    }

    public static string SplitSeparators()
    {
        var parts = "a:b,c".Split(new[] { ':', ',' }, StringSplitOptions.None);
        return parts[0] + parts[1] + parts[2];
    }

    public static int SplitEmpty() => "a b".Split("", StringSplitOptions.None).Length;

    public static int DateParts(int year)
    {
        var when = new DateTime(year, 3, 1, 23, 4, 5, 6);
        return when.DayOfYear * 10000 + (int)when.DayOfWeek * 1000 + when.Hour * 10 + when.Millisecond;
    }

    public static int OrderedQuery(int x)
    {
        int calls = 0;
        var source = new List<int> { x, 2, 3, 2 };
        var query = source.Where(v => v > 0).OrderBy(v => { calls++; return v % 2; }).Take(3);
        source.Add(4);
        int result = 0;
        foreach (var item in query) result = result * 10 + item;
        return result * 100 + calls;
    }

    public static int DictionaryMutation(int mode)
    {
        var map = new Dictionary<int, int> { [1] = 1, [2] = 2, [3] = 3 };
        int result = 0;
        try
        {
            foreach (var pair in map)
            {
                result = result * 10 + pair.Value;
                if (pair.Key != 1) continue;
                if (mode == 0) map.Add(4, 4);
                if (mode == 1) map[2] = 9;
                if (mode == 2) map.Remove(2);
                if (mode == 3) map.Clear();
            }
        }
        catch (InvalidOperationException) { return -result; }
        if (mode == 2)
        {
            map.Add(5, 5);
            foreach (var item in map) result = result * 10 + item.Value;
        }
        return result;
    }

    public static int DictionaryKeys(int x)
    {
        var items = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        items.Add("a", x);
        items["A"] = x + 1;
        items.Add("b", 2);
        int answer = 0;
        foreach (var pair in items) answer = answer * 10 + (pair.Key == "a" ? pair.Value : 4);
        return answer;
    }
}
