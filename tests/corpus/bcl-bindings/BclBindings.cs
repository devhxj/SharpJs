using System.Collections.Generic;
using System.Linq;
using System.Text;
using SharpJs.Web;

[Chunk("target-features.js")]
public static class TargetFeatures
{
    // The reference CoreCLR runs with JIT enabled. The SharpJs target has no managed JIT.
    public static bool ManagedCode() =>
        System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeSupported == !OperatingSystem.IsBrowser() &&
        System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeCompiled == !OperatingSystem.IsBrowser();
}

[Chunk("console-output.js")]
public static class ConsoleOutput
{
    public static void Clear()
    {
        // Windows 上重定向输出时可能没有可清空的控制台缓冲区。
        // 此语料只观察清屏是否写入文本，宿主调用与异常传播由 Node 测试单独验证。
        try { Console.Clear(); }
        catch (System.IO.IOException) { }
    }

    public static void Blank() => Console.WriteLine();
    public static void Integer(int value) => Console.WriteLine(value);
    public static void Text(string? text) => Console.WriteLine(text);
    public static void Interpolate(int a) => Console.WriteLine($"{a}bbbb");
    public static int Writers()
    {
        var error = Console.Error;
        var output = Console.Out;
        return error == Console.Error && output == Console.Out && output != error ? 1 : 0;
    }
    public static void WriteViaOutput(string? text) => Console.Out.WriteLine(text);
}

[Chunk("strings.js")]
public static class Strings
{
    public static string Empty() => string.Empty;
    public static string Repeat(int codeUnit, int count) => new((char)codeUnit, count);
    public static string ReplaceEmpty()
    {
        try { return "abc".Replace("", "x"); }
        catch (ArgumentException error) { return error.Message; }
    }
    public static string Concat3(string a, string? b, string c) => string.Concat(a, b, c);
    public static string Concat4(string a, string b, string? c, string d) => string.Concat(a, b, c, d);
    public static string Concat5(string a, string? b, string c, string? d, string e) => string.Concat(a, b, c, d, e);
    public static int Length(string s) => s.Length;
    public static bool Contains(string s, string value) => s.Contains(value);
    public static bool StartsWith(string s, string value) => s.StartsWith(value);
    public static bool EndsWith(string s, string value) => s.EndsWith(value);
    public static int IndexOf(string s, string value) => s.IndexOf(value);
    public static int LastIndexOf(string s, string value) => s.LastIndexOf(value);
    public static string Substring1(string s, int start) => s.Substring(start);
    public static string Substring(string s, int start, int length) => s.Substring(start, length);
    public static string Join(string? sep, string? a, string? b, string? c)
    {
        var arr = new string?[3];
        arr[0] = a;
        arr[1] = b;
        arr[2] = c;
        return string.Join(sep, arr);
    }
    public static string UpperLower(string s) => string.Concat(s.ToUpperInvariant(), "|", s.ToLowerInvariant());
    public static string Trim(string s) => s.Trim();
    public static string Replace(string s, string oldVal, string? newVal) => s.Replace(oldVal, newVal);

    public static string NullChecks(string? s)
    {
        var e = string.IsNullOrEmpty(s) ? "E" : "NE";
        var w = string.IsNullOrWhiteSpace(s) ? "W" : "NW";
        return string.Concat(e, ":", w);
    }

    public static string CompareEq(string? a, string? b)
    {
        var eq = a == b ? "1" : "0";
        var ne = a != b ? "1" : "0";
        return string.Concat(eq, ne);
    }
}

[Chunk("math-ops.js")]
public static class MathOps
{
    public static int PopCount32(int value) => int.PopCount(value);
    public static int PopCount64(ulong value) => System.Numerics.BitOperations.PopCount(value);
    public static int LeadingZeros32(int value) => int.LeadingZeroCount(value);
    public static int LeadingZeros64(ulong value) => System.Numerics.BitOperations.LeadingZeroCount(value);
    public static int Log2Bits32(uint value) => System.Numerics.BitOperations.Log2(value);
    public static int Log2Bits64(ulong value) => System.Numerics.BitOperations.Log2(value);
    public static string UnsupportedPlatform()
    {
        try { throw new PlatformNotSupportedException(); }
        catch (NotSupportedException error) { return error.Message; }
    }

    public static int AbsI32(int x) => Math.Abs(x);
    public static string AbsMessage(int x)
    {
        try { Math.Abs(x); return "ok"; }
        catch (OverflowException error) { return error.Message; }
    }
    public static int AbsSByte(int x) => Math.Abs((sbyte)x);
    public static int AbsShort(int x) => Math.Abs((short)x);
    public static long AbsNative(long x) => Math.Abs((nint)x);
    public static int MinMax(int a, int b) => Math.Max(a, b) * 100 + Math.Min(a, b);
    public static int Clamp(int value, int min, int max) => Math.Clamp(value, min, max);
    private static int order;
    private static int Argument(int position, int value)
    {
        order = order * 10 + position;
        return value;
    }
    public static string ClampMessage(int value, int min, int max)
    {
        order = 0;
        try
        {
            Math.Clamp(Argument(1, value), Argument(2, min), Argument(3, max));
            return "ok";
        }
        catch (ArgumentException error) { return error.Message; }
    }
    public static int ArgumentOrder() => order;

    // 只捕获目标异常。直接比较类型会漏掉符号扩展、舍入或资源消息错误。
    private static string InvalidBounds(Action call)
    {
        try { call(); return "ok"; }
        catch (ArgumentException error) { return error.Message; }
    }
    public static string ClampSByte() => InvalidBounds(() => Math.Clamp((sbyte)0, sbyte.MaxValue, sbyte.MinValue));
    public static string ClampByte() => InvalidBounds(() => Math.Clamp((byte)0, byte.MaxValue, byte.MinValue));
    public static string ClampShort() => InvalidBounds(() => Math.Clamp((short)0, short.MaxValue, short.MinValue));
    public static string ClampUShort() => InvalidBounds(() => Math.Clamp((ushort)0, ushort.MaxValue, ushort.MinValue));
    public static string ClampUInt() => InvalidBounds(() => Math.Clamp(0U, uint.MaxValue, 2147483648U));
    public static string ClampLong() => InvalidBounds(() => Math.Clamp(0L, long.MaxValue, long.MinValue));
    public static string ClampULong() => InvalidBounds(() => Math.Clamp(0UL, ulong.MaxValue, 9223372036854775809UL));
    public static string ClampNative() => InvalidBounds(() => Math.Clamp((nint)0, nint.MaxValue, nint.MinValue));
    public static string ClampUNative() => InvalidBounds(() => Math.Clamp((nuint)0, nuint.MaxValue, (nuint)1));
    public static ulong ClampUnsignedValue(ulong value, ulong min, ulong max) => Math.Clamp(value, min, max);
    public static int Sign(int value) => Math.Sign(value);
    public static long LongOps(long a, long b) => Math.Abs(a) + Math.Max(a, b) - Math.Min(a, b);
    public static long LongAbsMin() => Math.Abs(long.MinValue);
    public static double DoubleOps(double x) => Math.Sqrt(Math.Abs(x)) + Math.Pow(2.0, 3.0) + Math.Floor(x) + Math.Ceiling(x) + Math.Truncate(x) + Math.Sin(0.0) + Math.ScaleB(1.5, 2);
    public static double Acos(double x) => Math.Acos(x);
    public static double Asin(double x) => Math.Asin(x);
    public static double Asinh(double x) => Math.Asinh(x);
    public static double Atan(double x) => Math.Atan(x);
    public static double Atan2(double x, double y) => Math.Atan2(x, y);
    public static double Cbrt(double x) => Math.Cbrt(x);
    public static double Cos(double x) => Math.Cos(x);
    public static double Cosh(double x) => Math.Cosh(x);
    public static double Exp(double x) => Math.Exp(x);
    public static double Log(double x) => Math.Log(x);
    public static double Log10(double x) => Math.Log10(x);
    public static double Log2(double x) => Math.Log2(x);
    public static double Max(double x, double y) => Math.Max(x, y);
    public static double Min(double x, double y) => Math.Min(x, y);
    public static double Sinh(double x) => Math.Sinh(x);
    public static double Tan(double x) => Math.Tan(x);
    public static double Tanh(double x) => Math.Tanh(x);

    public static int SingleBits(float value) => BitConverter.SingleToInt32Bits(value);
    public static uint SingleUnsignedBits(float value) => BitConverter.SingleToUInt32Bits(value);
    public static float SingleFromBits(int bits) => BitConverter.Int32BitsToSingle(bits);
    public static float SingleFromUnsignedBits(uint bits) => BitConverter.UInt32BitsToSingle(bits);
    public static long DoubleBits(double value) => BitConverter.DoubleToInt64Bits(value);
    public static ulong DoubleUnsignedBits(double value) => BitConverter.DoubleToUInt64Bits(value);
    public static double DoubleFromBits(long bits) => BitConverter.Int64BitsToDouble(bits);
    public static double DoubleFromUnsignedBits(ulong bits) => BitConverter.UInt64BitsToDouble(bits);

    public static int ClassifySingle(int bits)
    {
        var x = SingleFromBits(bits);
        return (float.IsNormal(x) ? 1 : 0) | (float.IsSubnormal(x) ? 2 : 0) |
            (float.IsFinite(x) ? 4 : 0) | (float.IsInfinity(x) ? 8 : 0) | (float.IsNegative(x) ? 16 : 0);
    }

    public static int ClassifyDouble(long bits)
    {
        var x = DoubleFromBits(bits);
        return (double.IsNormal(x) ? 1 : 0) | (double.IsSubnormal(x) ? 2 : 0) |
            (double.IsFinite(x) ? 4 : 0) | (double.IsInfinity(x) ? 8 : 0) | (double.IsNegative(x) ? 16 : 0);
    }

    public static int DoubleFlags(double x)
    {
        var value = 1.0 / x;
        return (double.IsFinite(value) ? 1 : 0) | (double.IsInfinity(value) ? 2 : 0) |
            (double.IsNaN(x / x) ? 4 : 0) | (double.IsNegativeInfinity(-value) ? 8 : 0) |
            (double.IsPositiveInfinity(value) ? 16 : 0);
    }

    public static int SingleFlags(float x)
    {
        var value = 1f / x;
        return (float.IsFinite(value) ? 1 : 0) | (float.IsInfinity(value) ? 2 : 0) |
            (float.IsNaN(x / x) ? 4 : 0) | (float.IsNegativeInfinity(-value) ? 8 : 0) |
            (float.IsPositiveInfinity(value) ? 16 : 0);
    }
}

[Chunk("collections.js")]
public static class Collections
{
    public static int ListOps()
    {
        var list = new List<int>();
        list.Add(10);
        list.Add(20);
        list.Add(30);
        list[1] = 25;
        return list.Count * 100 + list[0] + list[1] + list[2];
    }

    public static int ListOutOfRange(int index)
    {
        var list = new List<int>();
        list.Add(5);
        return list[index];
    }

    public static long FindValue(long target)
    {
        var values = new List<long> { 1, 2, 3 };
        int calls = 0;
        long found = values.Find(value =>
        {
            ++calls;
            if (target != value) return false;
            values[calls - 1] = value + 10;
            return true;
        });
        return found * 100 + calls;
    }

    public static int FindStruct(bool match)
    {
        var values = new List<ArrPoint> { new ArrPoint { X = 3 } };
        var found = values.Find(point =>
        {
            point.Shift(5, 0);
            return match;
        });
        int result = found.X;
        found.Shift(8, 0);
        return result * 10 + values[0].X;
    }

    public static int FindReference(bool match)
    {
        var array = new[] { 4 };
        var values = new List<int[]> { array };
        var found = values.Find(item =>
        {
            item[0] += 3;
            return match;
        });
        return array[0] * 10 + (found == null ? 0 : found[0]);
    }

    public static int FindEmpty() => new List<System.Index>().Find(_ => throw new InvalidOperationException()).Value;
    public static int FindNull() => new List<int>().Find(null!);
    public static int FindThrows() => new List<int> { 42 }.Find(_ => throw new InvalidOperationException());

    public static int MaterializeByDelegate(int value)
    {
        Func<IEnumerable<int>, List<int>> create = Enumerable.ToList<int>;
        var first = create(new[] { value });
        object empty = create(new int[0]);
        return (empty is List<int> ? 100 : 0) + (empty is IEnumerable<object> ? 10 : 0) + first[0];
    }

    public static int CaptureSequence(bool missing)
    {
        IEnumerable<int> source = missing ? null! : new[] { 7 };
        Func<List<int>> create = source.ToList;
        source = new[] { 9 };
        try { return create()[0] * 10 + source.First(); }
        catch (ArgumentNullException) { return -1; }
    }

    public static long CaptureFind(long target)
    {
        var original = new List<long> { 3, 4 };
        int calls = 0;
        List<long> Capture() { ++calls; return original; }
        Func<Predicate<long>, long> find = Capture().Find;
        var again = new Func<Predicate<long>, long>(original.Find);
        var other = new Func<Predicate<long>, long>(new List<long>().Find);
        if (find != again || find == other) return -1;
        original.Add(5);
        return find(n => n == target) * 100 + find(n => n == 4) * 10 + calls;
    }

    public static int FindByDelegate(bool match)
    {
        var values = new List<ArrPoint>();
        Action<ArrPoint> add = values.Add;
        var point = new ArrPoint { X = 3 };
        add(point);
        point.Shift(8, 0);
        Func<Predicate<ArrPoint>, ArrPoint> find = values.Find;
        var result = find(p => { p.Shift(7, 0); return match; });
        int before = result.X;
        result.Shift(5, 0);
        return before * 100 + find(_ => false).X * 10 + values[0].X;
    }

    public static bool AddBooleanByDelegate(bool value)
    {
        var values = new List<bool>();
        Action<bool> add = values.Add;
        add(value);
        return values.Contains(value);
    }

    public static int BoxedIndex(int length)
    {
        var index = new System.Index(2, true);
        Func<int, int> offset = index.GetOffset;
        index = new System.Index(1);
        return offset(length) * 10 + index.GetOffset(length);
    }

    public static int DictOps()
    {
        var map = new Dictionary<string, int>();
        map["a"] = 10;
        map["b"] = 32;
        var has = map.ContainsKey("a") ? 1 : 0;
        return map.Count * 100 + map["a"] + map["b"] + has;
    }

    public static int DictMissing(string key)
    {
        var map = new Dictionary<string, int>();
        map["ok"] = 1;
        return map[key];
    }

    public static int DictTryGet(string key)
    {
        var map = new Dictionary<string, int>();
        map["hit"] = 42;
        return map.TryGetValue(key, out var val) ? val : -1;
    }

    public static int DictOrdinal(string key)
    {
        var map = new Dictionary<string, int>(StringComparer.Ordinal);
        map["Abc"] = 11;
        return map.TryGetValue(key, out var val) ? val : -1;
    }

    public static int DictIgnoreCase(string key)
    {
        var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        map["Abc"] = 77;
        return map.TryGetValue(key, out var val) ? val : -1;
    }

    public static int LinqPipeline(int minVal)
    {
        var list = new List<int>();
        list.Add(1);
        list.Add(2);
        list.Add(3);
        list.Add(4);
        list.Add(5);
        var filtered = list.Where(x => x >= minVal).Select(x => x * 2);
        var count = filtered.Count();
        var sum = filtered.Sum();
        return count * 100 + sum;
    }

    public static int LinqDeferredFirst()
    {
        var calls = 0;
        var values = new List<int> { 1, 2, 3 };
        var query = values.Where(n => { calls++; return n > 1; }).Select(n => n * 10);
        var before = calls;
        var first = query.First();
        var after = calls;
        return before * 10000 + after * 1000 + first + query.First() + calls;
    }

    public static int LinqCheckedSum() => new List<int> { int.MaxValue, 1 }.Sum();

    public static int LinqPredicateThrows()
        => new List<int> { 1, 2 }.Where(n => n == 2 ? throw new ArgumentException("predicate") : true).Count();

    public static int LinqFirstEmpty(bool empty)
    {
        var list = new List<int>();
        if (!empty) list.Add(77);
        return list.First();
    }

    public static int LinqToList()
    {
        var list = new List<int>();
        list.Add(2);
        list.Add(3);
        list.Add(4);
        var doubled = list.Select(x => x * 10).ToList();
        return doubled.Count * 1000 + doubled[0] + doubled[1] + doubled[2];
    }

    public static int SequenceIdentity(int mode)
    {
        // 空序列没有可供猜测类型的首项。只有只读接口允许引用协变，数组还允许 IList<object>。
        object source = mode switch
        {
            0 => new string[0],
            1 => new List<string>(),
            2 => new string[0].ToList(),
            _ => new int[0].ToList()
        };
        return (source is System.Array ? 1 : 0) + (source is List<string> ? 2 : 0)
            + (source is IEnumerable<object> ? 4 : 0) + (source is IList<object> ? 8 : 0)
            + (source is IReadOnlyList<object> ? 16 : 0) + (source is List<int> ? 32 : 0);
    }

    public static int MaterializedFirst(int value)
    {
        System.Collections.IEnumerable source = new[] { value }.ToList();
        foreach (object item in source) return (int)item;
        return 0;
    }

    public static bool SortInvalidatesEnumerator(bool materialize)
    {
        var list = materialize ? new int[0].ToList() : new List<int>();
        var iterator = list.GetEnumerator();
        list.Sort();
        try { return iterator.MoveNext(); }
        catch (InvalidOperationException) { return true; }
    }

    public static int HashSetOps()
    {
        var set = new HashSet<int>();
        var a1 = set.Add(10) ? 1 : 0;
        var a2 = set.Add(10) ? 1 : 0;
        set.Add(20);
        var has = set.Contains(10) ? 1 : 0;
        var rem = set.Remove(20) ? 1 : 0;
        var c1 = set.Count;
        set.Clear();
        return a1 * 10000 + a2 * 1000 + has * 100 + rem * 10 + c1 * 2 + set.Count;
    }

    public static int HashSetIgnoreCase(string key)
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        set.Add("Hello");
        return set.Contains(key) ? 1 : 0;
    }

    public static string StringBuilderOps()
    {
        var sb = new StringBuilder();
        sb.Append("n=").Append(-42).Append('|');
        var len1 = sb.Length;
        sb.Clear();
        sb.Append("ok:").Append(len1);
        return sb.ToString();
    }

    public static string StringBuilderNullAndChar()
    {
        var sb = new StringBuilder(null);
        sb.Append((string?)null).Append('Z').Append("!");
        return string.Concat(sb.ToString(), ":", sb.Length == 2 ? "2" : "x");
    }

    public static int ListExtras()
    {
        var list = new List<int>();
        list.Add(10);
        list.Add(20);
        list.Add(30);
        var has20 = list.Contains(20) ? 1 : 0;
        list.RemoveAt(1);
        var has20After = list.Contains(20) ? 1 : 0;
        var countAfterRemove = list.Count;
        list.Clear();
        return has20 * 1000 + has20After * 100 + countAfterRemove * 10 + list.Count;
    }

    public static int DictExtras()
    {
        var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        map["Alpha"] = 1;
        map["Beta"] = 2;
        var r1 = map.Remove("alpha") ? 1 : 0;
        var r2 = map.Remove("missing") ? 1 : 0;
        var c1 = map.Count;
        map.Clear();
        return r1 * 1000 + r2 * 100 + c1 * 10 + map.Count;
    }

    public static int StackOps()
    {
        var s = new Stack<int>();
        s.Push(1);
        s.Push(2);
        s.Push(3);
        var top = s.Peek();
        var p1 = s.Pop();
        var p2 = s.Pop();
        return top * 1000 + p1 * 100 + p2 * 10 + s.Count;
    }

    public static int StackEmptyThrows()
    {
        var s = new Stack<int>();
        return s.Pop();
    }

    public static int QueueOps()
    {
        var q = new Queue<int>();
        q.Enqueue(4);
        q.Enqueue(5);
        q.Enqueue(6);
        var head = q.Peek();
        var d1 = q.Dequeue();
        var d2 = q.Dequeue();
        return head * 1000 + d1 * 100 + d2 * 10 + q.Count;
    }

    public static int QueueEmptyThrows()
    {
        var q = new Queue<int>();
        return q.Dequeue();
    }
}

internal class Animal
{
    public virtual string Kind() => "animal";
}

internal sealed class Dog : Animal
{
    public override string Kind() => "dog";
}

internal struct ArrPoint
{
    public int X;
    public int Y;
    public void Shift(int dx, int dy)
    {
        X += dx;
        Y += dy;
    }
}

[Chunk("arrays.js")]
public static class Arrays
{
    public static int IntArraySum(int len)
    {
        var arr = new int[len];
        for (var i = 0; i < arr.Length; i++) arr[i] = i + 1;
        var sum = 0;
        for (var i = 0; i < arr.Length; i++) sum += arr[i];
        return sum;
    }

    public static int IntArrayOutOfRange(int index)
    {
        var arr = new int[2];
        arr[0] = 10;
        arr[1] = 20;
        return arr[index];
    }

    public static int IntArrayNegativeLength(int len)
    {
        var arr = new int[len];
        return arr.Length;
    }

    public static int ByteArrayWrap()
    {
        var arr = new byte[2];
        arr[0] = unchecked((byte)300);
        arr[1] = 7;
        return arr[0] * 10 + arr[1];
    }

    public static long LongArrayRoundTrip()
    {
        var arr = new long[2];
        arr[0] = long.MaxValue;
        arr[1] = -5L;
        return unchecked(arr[0] + arr[1]);
    }

    public static string StringArrayRoundTrip()
    {
        var arr = new string?[3];
        arr[0] = "alpha";
        arr[1] = null;
        arr[2] = "omega";
        return string.Concat(string.Concat(arr[0], "|", arr[1]), "|", arr[2]);
    }

    public static string CovariantArrayValid()
    {
        Animal[] arr = new Dog[2];
        arr[0] = new Dog();
        return arr[0].Kind();
    }

    public static void CovariantArrayMismatch()
    {
        Animal[] arr = new Dog[2];
        arr[0] = new Animal();
    }

    public static int StructArrayElemMutate()
    {
        var arr = new ArrPoint[2];
        arr[0].X = 10;
        arr[0].Y = 20;
        arr[0].Shift(3, 4);
        var copy = arr[0];
        copy.X = 999;
        return arr[0].X * 100 + arr[0].Y;
    }

    private static void Swap(ref int a, ref int b)
    {
        var tmp = a;
        a = b;
        b = tmp;
    }

    public static int IntArrayElemRefSwap()
    {
        var arr = new int[2];
        arr[0] = 3;
        arr[1] = 8;
        Swap(ref arr[0], ref arr[1]);
        return arr[0] * 10 + arr[1];
    }

    public static int NullArrayLenThrows()
    {
        int[]? arr = null;
        return arr!.Length;
    }
}

[Chunk("spans.js")]
public static class Spans
{
    public static int SliceSum(int len, int start, int count)
    {
        var arr = new int[len];
        for (var i = 0; i < arr.Length; i++) arr[i] = (i + 1) * 10;
        ReadOnlySpan<int> span = arr;
        var sub = span.Slice(start, count);
        var sum = 0;
        for (var i = 0; i < sub.Length; i++) sum += sub[i];
        return sum;
    }

    public static int SliceFromStart()
    {
        var arr = new int[4];
        arr[0] = 1;
        arr[1] = 2;
        arr[2] = 3;
        arr[3] = 4;
        ReadOnlySpan<int> span = arr;
        var tail = span.Slice(2);
        return tail[0] * 10 + tail[1];
    }

    public static int SliceOutOfRange()
    {
        var arr = new int[3];
        ReadOnlySpan<int> span = arr;
        return span.Slice(2, 5).Length;
    }

    public static int ItemOutOfRange()
    {
        var arr = new int[2];
        ReadOnlySpan<int> span = arr;
        return span[2];
    }

    public static int SpanMutateBackingArray()
    {
        var arr = new int[3];
        arr[0] = 1;
        arr[1] = 2;
        arr[2] = 3;
        Span<int> span = arr;
        span[1] = 99;
        ReadOnlySpan<int> ro = span;
        return arr[1] * 10 + ro[0];
    }

    public static int EmptySpanChecks()
    {
        int[]? nil = null;
        ReadOnlySpan<int> s1 = nil;
        var emptyArr = new int[0];
        ReadOnlySpan<int> s2 = emptyArr;
        return (s1.IsEmpty ? 1 : 0) * 100 + s1.Length * 10 + (s2.IsEmpty ? 1 : 0);
    }

    public static int SpanToArraySum()
    {
        var arr = new int[4];
        arr[0] = 5;
        arr[1] = 6;
        arr[2] = 7;
        arr[3] = 8;
        ReadOnlySpan<int> span = arr;
        var copy = span.Slice(1, 2).ToArray();
        copy[0] = 100;
        return arr[1] * 1000 + copy[0] + copy[1];
    }

    public static int SpanFromCtor()
    {
        var arr = new int[5];
        for (var i = 0; i < arr.Length; i++) arr[i] = i + 1;
        var span = new ReadOnlySpan<int>(arr, 1, 3);
        return span.Length * 100 + span[0] * 10 + span[2];
    }
}
